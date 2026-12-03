using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CasaDaEconomia.Editor
{
    public static class SceneBuilder
    {
        private const string CenaPath = "Assets/Scenes/CasaDaEconomia.unity";
        private const string CasaPath = "Assets/Models/CasaEconomia.fbx";
        private const string BracosPath = "Assets/Models/Externos/BracosFPS_Limpo.fbx";
        private const string TorneiraPath = "Assets/Models/ObjetosCasa/Torneira.fbx";
        private const string MateriaisPath = "Assets/Materials/DesafioInicial";

        private sealed class ReferenciasUI
        {
            public GameObject PainelPrompt;
            public GameObject PainelObjetivo;
            public TMP_Text TextoPrompt;
            public GameObject PainelAviso;
            public TMP_Text MensagemAviso;
            public Image PreenchimentoEconometro;
            public TMP_Text ValorEconometro;
        }

        [MenuItem("Tools/Casa da Economia/Atualizar interações na cena atual")]
        public static void AtualizarInteracoesCenaAtual()
        {
            Scene cena = SceneManager.GetActiveScene();
            if (!cena.IsValid() || string.IsNullOrEmpty(cena.path) ||
                !string.Equals(cena.path, CenaPath, System.StringComparison.OrdinalIgnoreCase))
            {
                EditorUtility.DisplayDialog("Cena incorreta",
                    $"Abra e salve a cena {CenaPath} antes de atualizar as interações.", "OK");
                return;
            }

            GameObject ambiente = EncontrarRaiz(cena, "Ambiente_CasaDaEconomia");
            JogadorPrimeiraPessoa jogador = EncontrarComponenteNaCena<JogadorPrimeiraPessoa>(cena);
            DesafioInicial desafio = EncontrarComponenteNaCena<DesafioInicial>(cena);
            if (ambiente == null || jogador == null || desafio == null)
            {
                EditorUtility.DisplayDialog("Cena incompleta",
                    "Não encontrei o ambiente, o jogador ou o controlador do desafio. " +
                    "A atualização foi cancelada sem apagar nenhum objeto.", "OK");
                return;
            }

            Transform portaPrincipal = EncontrarRecursivo(ambiente.transform, "Porta_Principal");
            if (portaPrincipal == null)
                throw new System.InvalidOperationException("O pivô Porta_Principal não foi encontrado no ambiente atual.");

            ConfigurarPortas(ambiente.transform, portaPrincipal);

            var dadosJogador = new SerializedObject(jogador);
            dadosJogador.FindProperty("desafioInicial").objectReferenceValue = desafio;
            dadosJogador.ApplyModifiedProperties();

            TMP_Text mensagem = EncontrarTextoNaCena(cena, "Mensagem");
            if (mensagem != null)
            {
                var dadosDesafio = new SerializedObject(desafio);
                dadosDesafio.FindProperty("mensagemAviso").objectReferenceValue = mensagem;
                dadosDesafio.ApplyModifiedProperties();
            }

            AtualizarRotuloEconometro(cena);

            Material agua = ObterOuCriarMaterial("Agua", new Color(0.16f, 0.56f, 0.78f, 0.42f), true);
            Material vermelho = ObterOuCriarMaterial("AlertaVermelho", new Color(0.90f, 0.08f, 0.06f), false);
            CriarDesafiosTorneirasInternas(ambiente.transform, desafio, agua, vermelho);
            CriarDesafioLuzesSala(cena, desafio, vermelho);
            CriarDesafioLuzesQuarto(cena, desafio, vermelho);
            CriarDesafioTelevisao(ambiente.transform, cena, desafio, vermelho);

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
            AssetDatabase.SaveAssets();
            Debug.Log("Interações atualizadas sem reconstruir ou apagar a cena atual.");
        }

        [MenuItem("Tools/Casa da Economia/Reconstruir cena do zero...")]
        public static void BuildScene()
        {
            bool confirmou = EditorUtility.DisplayDialog("Reconstruir cena do zero",
                "ATENÇÃO: esta operação substitui toda a cena CasaDaEconomia e apaga alterações manuais feitas nela. " +
                "Use 'Atualizar interações na cena atual' para preservar seu trabalho.",
                "Reconstruir e substituir", "Cancelar");
            if (!confirmou)
                return;

            BuildSceneInternal();
        }

        private static void BuildSceneInternal()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            GarantirRecursosTMP();
            GameObject casaAsset = AssetDatabase.LoadAssetAtPath<GameObject>(CasaPath);
            GameObject bracosAsset = AssetDatabase.LoadAssetAtPath<GameObject>(BracosPath);
            GameObject torneiraAsset = AssetDatabase.LoadAssetAtPath<GameObject>(TorneiraPath);
            if (casaAsset == null || bracosAsset == null || torneiraAsset == null)
                throw new System.InvalidOperationException("Casa, braços FPS ou torneira não foram importados corretamente.");

            Scene cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject ambiente = ConfigurarAmbiente(casaAsset);
            CriarIluminacao();
            JogadorPrimeiraPessoa jogador = CriarJogador(bracosAsset, out Camera cameraJogador);
            ReferenciasUI ui = CriarInterface();
            DesafioInicial desafio = CriarDesafioInicial(ambiente, torneiraAsset, jogador, cameraJogador, ui);
            Material vermelho = ObterOuCriarMaterial("AlertaVermelho", new Color(0.90f, 0.08f, 0.06f), false);
            CriarDesafioLuzesSala(cena, desafio, vermelho);
            CriarDesafioLuzesQuarto(cena, desafio, vermelho);
            CriarDesafioTelevisao(ambiente.transform, cena, desafio, vermelho);
            var dadosJogador = new SerializedObject(jogador);
            dadosJogador.FindProperty("desafioInicial").objectReferenceValue = desafio;
            dadosJogador.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(cena, CenaPath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(CenaPath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("Cena CasaDaEconomia criada com o desafio inicial da torneira.");
        }

        public static void BuildSceneBatch() => BuildSceneInternal();

        public static void ImportarTMPBatch()
        {
            ImportarRecursosTMPDiretamente();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.SaveAssets();
        }

        private static void GarantirRecursosTMP()
        {
            const string fontePath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontePath) == null)
            {
                ImportarRecursosTMPDiretamente();
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
        }

        private static void ImportarRecursosTMPDiretamente()
        {
            string[] pacotes = Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage",
                SearchOption.AllDirectories);
            if (pacotes.Length == 0)
                throw new FileNotFoundException("O pacote TMP Essential Resources não foi encontrado.");
            AssetDatabase.ImportPackage(Path.GetFullPath(pacotes[0]), false);
        }

        private static GameObject ConfigurarAmbiente(GameObject casaAsset)
        {
            var ambiente = PrefabUtility.InstantiatePrefab(casaAsset) as GameObject;
            ambiente.name = "Ambiente_CasaDaEconomia";
            ambiente.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(-90f, 0f, 0f));
            int colisores = 0;
            foreach (MeshFilter filtro in ambiente.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filtro.sharedMesh == null || filtro.GetComponent<Collider>() != null)
                    continue;
                var colisor = filtro.gameObject.AddComponent<MeshCollider>();
                colisor.sharedMesh = filtro.sharedMesh;
                colisores++;
            }
            foreach (Transform objeto in ambiente.GetComponentsInChildren<Transform>(true))
            {
                bool movel = objeto.name.StartsWith("Folha_") || objeto.name.StartsWith("Porta_");
                GameObjectUtility.SetStaticEditorFlags(objeto.gameObject, movel ? 0 :
                    StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic |
                    StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
            }
            Bounds limites = CalcularLimites(ambiente);
            Debug.Log($"Ambiente: {limites.size}, centro {limites.center}, colisores adicionados: {colisores}.");
            return ambiente;
        }

        private static Bounds CalcularLimites(GameObject raiz)
        {
            Renderer[] renderizadores = raiz.GetComponentsInChildren<Renderer>(true);
            Bounds limites = renderizadores[0].bounds;
            for (int i = 1; i < renderizadores.Length; i++)
                limites.Encapsulate(renderizadores[i].bounds);
            return limites;
        }

        private static void CriarIluminacao()
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.68f, 0.78f, 0.88f);
            RenderSettings.ambientEquatorColor = new Color(0.48f, 0.47f, 0.42f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.25f, 0.22f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.68f, 0.77f, 0.80f);
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 40f;
            RenderSettings.fogEndDistance = 85f;
            var sol = new GameObject("Sol");
            sol.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            var luzSol = sol.AddComponent<Light>();
            luzSol.type = LightType.Directional;
            luzSol.color = new Color(1f, 0.91f, 0.76f);
            luzSol.intensity = 1.15f;
            luzSol.shadows = LightShadows.Soft;
            CriarLuzInterna("Luz_Sala", new Vector3(-4.8f, 2.8f, -6.0f), 7f);
            CriarLuzInterna("Luz_Cozinha", new Vector3(3.4f, 2.8f, -5.2f), 6f);
            CriarLuzInterna("Luz_Quarto", new Vector3(-0.5f, 2.7f, 5.0f), 5f);
            CriarLuzInterna("Luz_Banheiro", new Vector3(5.4f, 2.7f, 3.8f), 4f);
        }

        private static void CriarLuzInterna(string nome, Vector3 posicao, float alcance)
        {
            var objeto = new GameObject(nome);
            objeto.transform.position = posicao;
            var luz = objeto.AddComponent<Light>();
            luz.type = LightType.Point;
            luz.color = new Color(1f, 0.82f, 0.62f);
            luz.intensity = 1.4f;
            luz.range = alcance;
            luz.shadows = LightShadows.None;
        }

        private static JogadorPrimeiraPessoa CriarJogador(GameObject bracosAsset, out Camera camera)
        {
            var jogador = new GameObject("Jogador");
            jogador.transform.position = new Vector3(0f, 0.15f, 14.0f);
            jogador.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            var controlador = jogador.AddComponent<CharacterController>();
            controlador.height = 1.8f;
            controlador.radius = 0.3f;
            controlador.center = new Vector3(0f, 0.9f, 0f);
            controlador.stepOffset = 0.3f;
            controlador.slopeLimit = 45f;

            var cameraObjeto = new GameObject("CameraJogador");
            cameraObjeto.transform.SetParent(jogador.transform, false);
            cameraObjeto.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            camera = cameraObjeto.AddComponent<Camera>();
            camera.fieldOfView = 65f;
            camera.nearClipPlane = 0.03f;
            camera.farClipPlane = 100f;
            camera.clearFlags = CameraClearFlags.Skybox;
            cameraObjeto.tag = "MainCamera";
            cameraObjeto.AddComponent<AudioListener>();

            var bracos = PrefabUtility.InstantiatePrefab(bracosAsset) as GameObject;
            bracos.name = "BracosFPS";
            bracos.transform.SetParent(cameraObjeto.transform, false);
            bracos.transform.localPosition = new Vector3(0f, -0.30f, 0.38f);
            bracos.transform.localRotation = Quaternion.identity;
            bracos.transform.localScale = Vector3.one * 1.8f;
            foreach (Renderer renderizador in bracos.GetComponentsInChildren<Renderer>(true))
            {
                renderizador.shadowCastingMode = ShadowCastingMode.Off;
                renderizador.receiveShadows = false;
            }

            var animacaoBracos = cameraObjeto.AddComponent<BracosPrimeiraPessoa>();
            var jogadorFps = jogador.AddComponent<JogadorPrimeiraPessoa>();
            var dadosBracos = new SerializedObject(animacaoBracos);
            dadosBracos.FindProperty("bracos").objectReferenceValue = bracos.transform;
            dadosBracos.FindProperty("distanciaAcao").floatValue = 0.10f;
            dadosBracos.ApplyModifiedPropertiesWithoutUndo();
            var dadosJogador = new SerializedObject(jogadorFps);
            dadosJogador.FindProperty("cameraJogador").objectReferenceValue = cameraObjeto.transform;
            dadosJogador.FindProperty("bracos").objectReferenceValue = animacaoBracos;
            dadosJogador.ApplyModifiedPropertiesWithoutUndo();
            return jogadorFps;
        }

        private static DesafioInicial CriarDesafioInicial(GameObject ambiente, GameObject torneiraAsset,
            JogadorPrimeiraPessoa jogador, Camera cameraJogador, ReferenciasUI ui)
        {
            Transform porta = EncontrarRecursivo(ambiente.transform, "Porta_Principal");
            if (porta == null)
                throw new System.InvalidOperationException("O pivô Porta_Principal não foi encontrado no FBX da casa.");
            ConfigurarPortas(ambiente.transform, porta);

            Material vermelho = ObterOuCriarMaterial("AlertaVermelho", new Color(0.90f, 0.08f, 0.06f), false);
            Material agua = ObterOuCriarMaterial("Agua", new Color(0.16f, 0.56f, 0.78f, 0.42f), true);
            Material concreto = ObterOuCriarMaterial("PedestalConcreto", new Color(0.42f, 0.45f, 0.40f), false);
            GameObject avisoPortaBloqueada = CriarAvisoPortaBloqueada(porta, vermelho);

            var pontoTorneira = new GameObject("Desafio_TorneiraJardim");
            pontoTorneira.transform.position = new Vector3(0f, 0f, 10.3f);
            var interacaoTorneira = pontoTorneira.AddComponent<InteragivelDesafioInicial>();
            interacaoTorneira.Configurar(TipoInteracaoInicial.Torneira);
            var areaInteracao = pontoTorneira.AddComponent<BoxCollider>();
            areaInteracao.center = new Vector3(0f, 1.15f, 0f);
            areaInteracao.size = new Vector3(1.0f, 2.2f, 1.0f);

            GameObject coluna = GameObject.CreatePrimitive(PrimitiveType.Cube);
            coluna.name = "ColunaHidraulica";
            coluna.transform.SetParent(pontoTorneira.transform, false);
            coluna.transform.localPosition = new Vector3(0f, 0.48f, 0f);
            coluna.transform.localScale = new Vector3(0.42f, 0.96f, 0.34f);
            coluna.GetComponent<Renderer>().sharedMaterial = concreto;
            Object.DestroyImmediate(coluna.GetComponent<Collider>());

            GameObject tampo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tampo.name = "TampoColuna";
            tampo.transform.SetParent(pontoTorneira.transform, false);
            tampo.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            tampo.transform.localScale = new Vector3(0.52f, 0.10f, 0.44f);
            tampo.GetComponent<Renderer>().sharedMaterial = concreto;
            Object.DestroyImmediate(tampo.GetComponent<Collider>());

            var torneira = PrefabUtility.InstantiatePrefab(torneiraAsset) as GameObject;
            torneira.name = "TorneiraExterna";
            torneira.transform.SetParent(pontoTorneira.transform, false);
            torneira.transform.localPosition = new Vector3(0f, 1.02f, 0.02f);
            torneira.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            torneira.transform.localScale = Vector3.one * 1.70f;
            Transform comando = EncontrarContendo(torneira.transform, "Comando");
            if (comando == null)
                throw new System.InvalidOperationException("O comando móvel da torneira não foi encontrado.");

            GameObject poca = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            poca.name = "PocaAgua";
            poca.transform.SetParent(pontoTorneira.transform, false);
            poca.transform.localPosition = new Vector3(0f, 0.012f, 0.32f);
            poca.transform.localScale = new Vector3(0.68f, 0.006f, 0.46f);
            poca.GetComponent<Renderer>().sharedMaterial = agua;
            Object.DestroyImmediate(poca.GetComponent<Collider>());

            var pingosObjeto = new GameObject("PingosAgua");
            pingosObjeto.transform.SetParent(pontoTorneira.transform, false);
            pingosObjeto.transform.localPosition = new Vector3(0f, 1.43f, 0.31f);
            pingosObjeto.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            ParticleSystem pingos = pingosObjeto.AddComponent<ParticleSystem>();
            var principal = pingos.main;
            principal.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.72f);
            principal.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 0.78f);
            principal.startSize = new ParticleSystem.MinMaxCurve(0.026f, 0.042f);
            principal.startColor = new Color(0.30f, 0.74f, 0.92f, 0.82f);
            principal.gravityModifier = 0.25f;
            principal.simulationSpace = ParticleSystemSimulationSpace.World;
            principal.maxParticles = 18;
            var emissao = pingos.emission;
            emissao.rateOverTime = 10f;
            var forma = pingos.shape;
            forma.shapeType = ParticleSystemShapeType.Cone;
            forma.angle = 1.5f;
            forma.radius = 0.012f;
            var renderizadorPingos = pingosObjeto.GetComponent<ParticleSystemRenderer>();
            renderizadorPingos.sharedMaterial = agua;
            renderizadorPingos.renderMode = ParticleSystemRenderMode.Billboard;

            Transform exclamacao = CriarExclamacao(pontoTorneira.transform, vermelho);
            var controladorObjeto = new GameObject("Controlador_DesafioInicial");
            DesafioInicial desafio = controladorObjeto.AddComponent<DesafioInicial>();
            var dados = new SerializedObject(desafio);
            dados.FindProperty("cameraJogador").objectReferenceValue = cameraJogador;
            dados.FindProperty("jogador").objectReferenceValue = jogador;
            dados.FindProperty("comandoTorneira").objectReferenceValue = comando;
            dados.FindProperty("pontoTorneira").objectReferenceValue = pontoTorneira.transform;
            dados.FindProperty("pingos").objectReferenceValue = pingos;
            dados.FindProperty("poca").objectReferenceValue = poca;
            dados.FindProperty("exclamacao").objectReferenceValue = exclamacao;
            dados.FindProperty("portaPrincipal").objectReferenceValue = porta;
            dados.FindProperty("avisoPortaBloqueada").objectReferenceValue = avisoPortaBloqueada;
            dados.FindProperty("painelPrompt").objectReferenceValue = ui.PainelPrompt;
            dados.FindProperty("painelObjetivo").objectReferenceValue = ui.PainelObjetivo;
            dados.FindProperty("textoPrompt").objectReferenceValue = ui.TextoPrompt;
            dados.FindProperty("painelAviso").objectReferenceValue = ui.PainelAviso;
            dados.FindProperty("mensagemAviso").objectReferenceValue = ui.MensagemAviso;
            dados.FindProperty("preenchimentoEconometro").objectReferenceValue = ui.PreenchimentoEconometro;
            dados.FindProperty("valorEconometro").objectReferenceValue = ui.ValorEconometro;
            dados.ApplyModifiedPropertiesWithoutUndo();
            CriarDesafiosTorneirasInternas(ambiente.transform, desafio, agua, vermelho);
            return desafio;
        }

        private static void ConfigurarPortas(Transform ambiente, Transform portaPrincipal)
        {
            int quantidade = 0;
            foreach (Transform objeto in ambiente.GetComponentsInChildren<Transform>(true))
            {
                if (!objeto.name.StartsWith("Porta_"))
                    continue;

                PortaInteragivel porta = objeto.GetComponent<PortaInteragivel>();
                if (porta == null)
                    porta = objeto.gameObject.AddComponent<PortaInteragivel>();
                porta.Configurar(objeto == portaPrincipal);
                quantidade++;
            }

            if (quantidade == 0)
                throw new System.InvalidOperationException("Nenhum pivô de porta foi encontrado no FBX da casa.");
        }

        private static void CriarDesafiosTorneirasInternas(Transform ambiente, DesafioInicial controlador,
            Material agua, Material vermelho)
        {
            CriarDesafioTorneiraInterna(ambiente, controlador, agua, vermelho, "Cozinha");
            CriarDesafioTorneiraInterna(ambiente, controlador, agua, vermelho, "Banheiro");
        }

        private static void CriarDesafioTorneiraInterna(Transform ambiente, DesafioInicial controlador,
            Material agua, Material vermelho, string ambienteNome)
        {
            Transform torneira = EncontrarRecursivo(ambiente, $"Torneira_{ambienteNome}");
            Transform comando = EncontrarRecursivo(ambiente, $"Comando_Torneira_{ambienteNome}");
            if (torneira == null || comando == null)
                throw new System.InvalidOperationException($"A torneira ou o comando de {ambienteNome} não foi encontrado.");

            if (torneira.GetComponent<TorneiraInternaInteragivel>() != null)
                return;

            Vector3 saidaAgua = torneira.TransformPoint(new Vector3(0f, -0.18f, 0.204f));

            GameObject poca = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            poca.name = $"PocaAgua_{ambienteNome}";
            poca.transform.position = saidaAgua + Vector3.down * 0.30f;
            poca.transform.localScale = new Vector3(0.22f, 0.006f, 0.16f);
            poca.GetComponent<Renderer>().sharedMaterial = agua;
            Object.DestroyImmediate(poca.GetComponent<Collider>());

            var pingosObjeto = new GameObject($"PingosAgua_{ambienteNome}");
            pingosObjeto.transform.position = saidaAgua;
            pingosObjeto.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            ParticleSystem pingos = pingosObjeto.AddComponent<ParticleSystem>();
            var principal = pingos.main;
            principal.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.72f);
            principal.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 0.78f);
            principal.startSize = new ParticleSystem.MinMaxCurve(0.026f, 0.042f);
            principal.startColor = new Color(0.30f, 0.74f, 0.92f, 0.82f);
            principal.gravityModifier = 0.25f;
            principal.simulationSpace = ParticleSystemSimulationSpace.World;
            principal.maxParticles = 18;
            var emissao = pingos.emission;
            emissao.rateOverTime = 10f;
            var forma = pingos.shape;
            forma.shapeType = ParticleSystemShapeType.Cone;
            forma.angle = 1.5f;
            forma.radius = 0.012f;
            var renderizador = pingosObjeto.GetComponent<ParticleSystemRenderer>();
            renderizador.sharedMaterial = agua;
            renderizador.renderMode = ParticleSystemRenderMode.Billboard;

            Transform exclamacao = CriarExclamacao(null, vermelho);
            exclamacao.name = $"Alerta_Exclamacao_{ambienteNome}";
            exclamacao.position = saidaAgua + Vector3.up * 0.62f;
            exclamacao.localScale = Vector3.one * 0.65f;

            TorneiraInternaInteragivel interacao = torneira.gameObject.AddComponent<TorneiraInternaInteragivel>();
            var dados = new SerializedObject(interacao);
            dados.FindProperty("comando").objectReferenceValue = comando;
            dados.FindProperty("pingos").objectReferenceValue = pingos;
            dados.FindProperty("poca").objectReferenceValue = poca;
            dados.FindProperty("exclamacao").objectReferenceValue = exclamacao;
            dados.FindProperty("controlador").objectReferenceValue = controlador;
            dados.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CriarDesafioLuzesSala(Scene cena, DesafioInicial controlador, Material vermelho)
        {
            if (EncontrarRaiz(cena, "Desafio_LuzesSala") != null)
                return;

            GameObject luzSalaObjeto = EncontrarRaiz(cena, "Luz_Sala");
            Light luzSala = luzSalaObjeto != null ? luzSalaObjeto.GetComponent<Light>() : null;
            if (luzSala == null)
                throw new System.InvalidOperationException("A luz Luz_Sala não foi encontrada na cena atual.");

            Material placaMaterial = ObterOuCriarMaterial("InterruptorPlaca", new Color(0.82f, 0.79f, 0.68f), false);
            Material teclaMaterial = ObterOuCriarMaterial("InterruptorTecla", new Color(0.20f, 0.22f, 0.20f), false);
            Material luzLigada = ObterOuCriarMaterial("LuminariaSalaLigada", new Color(1f, 0.83f, 0.48f), false);
            Material luzDesligada = ObterOuCriarMaterial("LuminariaSalaDesligada", new Color(0.32f, 0.34f, 0.32f), false);
            luzLigada.EnableKeyword("_EMISSION");
            luzLigada.SetColor("_EmissionColor", new Color(1.3f, 0.86f, 0.38f));
            luzDesligada.DisableKeyword("_EMISSION");
            EditorUtility.SetDirty(luzLigada);
            EditorUtility.SetDirty(luzDesligada);

            var desafio = new GameObject("Desafio_LuzesSala");
            desafio.transform.position = new Vector3(-3.72f, 1.25f, -2.80f);

            GameObject placa = GameObject.CreatePrimitive(PrimitiveType.Cube);
            placa.name = "Placa_InterruptorSala";
            placa.transform.SetParent(desafio.transform, false);
            placa.transform.localScale = new Vector3(0.06f, 0.28f, 0.20f);
            placa.GetComponent<Renderer>().sharedMaterial = placaMaterial;

            GameObject tecla = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tecla.name = "Tecla_InterruptorSala";
            tecla.transform.SetParent(desafio.transform, false);
            tecla.transform.localPosition = new Vector3(0.055f, 0f, 0f);
            tecla.transform.localScale = new Vector3(0.045f, 0.12f, 0.075f);
            tecla.GetComponent<Renderer>().sharedMaterial = teclaMaterial;
            Object.DestroyImmediate(tecla.GetComponent<Collider>());

            Transform exclamacao = CriarExclamacao(desafio.transform, vermelho);
            exclamacao.name = "Alerta_Exclamacao_LuzesSala";
            exclamacao.localPosition = new Vector3(0f, 0.72f, 0f);
            exclamacao.localScale = Vector3.one * 0.65f;

            Renderer[] luminarias = new Renderer[2];
            Vector3[] posicoes =
            {
                new Vector3(-5.55f, 3.43f, -5.35f),
                new Vector3(-2.55f, 3.43f, -5.35f)
            };
            for (int i = 0; i < posicoes.Length; i++)
            {
                GameObject luminaria = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                luminaria.name = $"Luminaria_Teto_Sala_{i + 1}";
                luminaria.transform.SetParent(desafio.transform, true);
                luminaria.transform.position = posicoes[i];
                luminaria.transform.localScale = new Vector3(0.30f, 0.035f, 0.30f);
                luminarias[i] = luminaria.GetComponent<Renderer>();
                luminarias[i].sharedMaterial = luzLigada;
                Object.DestroyImmediate(luminaria.GetComponent<Collider>());
            }

            luzSala.enabled = true;
            InterruptorLuzInteragivel interacao = desafio.AddComponent<InterruptorLuzInteragivel>();
            var dados = new SerializedObject(interacao);
            dados.FindProperty("tecla").objectReferenceValue = tecla.transform;
            SerializedProperty luzes = dados.FindProperty("luzes");
            luzes.arraySize = 1;
            luzes.GetArrayElementAtIndex(0).objectReferenceValue = luzSala;
            SerializedProperty renderizadores = dados.FindProperty("luminarias");
            renderizadores.arraySize = luminarias.Length;
            for (int i = 0; i < luminarias.Length; i++)
                renderizadores.GetArrayElementAtIndex(i).objectReferenceValue = luminarias[i];
            dados.FindProperty("materialLigado").objectReferenceValue = luzLigada;
            dados.FindProperty("materialDesligado").objectReferenceValue = luzDesligada;
            dados.FindProperty("exclamacao").objectReferenceValue = exclamacao;
            dados.FindProperty("controlador").objectReferenceValue = controlador;
            dados.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CriarDesafioLuzesQuarto(Scene cena, DesafioInicial controlador, Material vermelho)
        {
            if (EncontrarRaiz(cena, "Desafio_LuzesQuarto") != null)
                return;

            GameObject luzQuartoObjeto = EncontrarRaiz(cena, "Luz_Quarto");
            Light luzQuarto = luzQuartoObjeto != null ? luzQuartoObjeto.GetComponent<Light>() : null;
            if (luzQuarto == null)
                throw new System.InvalidOperationException("A luz Luz_Quarto não foi encontrada na cena atual.");

            Material placaMaterial = ObterOuCriarMaterial("InterruptorPlaca", new Color(0.82f, 0.79f, 0.68f), false);
            Material teclaMaterial = ObterOuCriarMaterial("InterruptorTecla", new Color(0.20f, 0.22f, 0.20f), false);
            Material luzLigada = ObterOuCriarMaterial("LuminariaQuartoLigada", new Color(1f, 0.83f, 0.48f), false);
            Material luzDesligada = ObterOuCriarMaterial("LuminariaQuartoDesligada", new Color(0.32f, 0.34f, 0.32f), false);
            luzLigada.EnableKeyword("_EMISSION");
            luzLigada.SetColor("_EmissionColor", new Color(1.3f, 0.86f, 0.38f));
            luzDesligada.DisableKeyword("_EMISSION");
            EditorUtility.SetDirty(luzLigada);
            EditorUtility.SetDirty(luzDesligada);

            var desafio = new GameObject("Desafio_LuzesQuarto");

            // A parede divisória está centrada em x=-4 com 0,5 m de espessura.
            // x=-3,72 deixa a placa encostada na face interna x=-3,75 e voltada para dentro do quarto.
            desafio.transform.position = new Vector3(-3.72f, 1.25f, 4.05f);

            GameObject placa = GameObject.CreatePrimitive(PrimitiveType.Cube);
            placa.name = "Placa_InterruptorQuarto";
            placa.transform.SetParent(desafio.transform, false);
            placa.transform.localScale = new Vector3(0.06f, 0.28f, 0.20f);
            placa.GetComponent<Renderer>().sharedMaterial = placaMaterial;

            GameObject tecla = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tecla.name = "Tecla_InterruptorQuarto";
            tecla.transform.SetParent(desafio.transform, false);
            tecla.transform.localPosition = new Vector3(0.055f, 0f, 0f);
            tecla.transform.localScale = new Vector3(0.045f, 0.12f, 0.075f);
            tecla.GetComponent<Renderer>().sharedMaterial = teclaMaterial;
            Object.DestroyImmediate(tecla.GetComponent<Collider>());

            Transform exclamacao = CriarExclamacao(desafio.transform, vermelho);
            exclamacao.name = "Alerta_Exclamacao_LuzesQuarto";
            exclamacao.localPosition = new Vector3(0f, 0.72f, 0f);
            exclamacao.localScale = Vector3.one * 0.65f;

            // O eixo x/z coincide com o centro da Luz_Quarto já existente; y=3,43 fica sob a laje.
            GameObject luminaria = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            luminaria.name = "Luminaria_Teto_Quarto";
            luminaria.transform.SetParent(desafio.transform, true);
            luminaria.transform.position = new Vector3(luzQuarto.transform.position.x, 3.43f,
                luzQuarto.transform.position.z);
            luminaria.transform.localScale = new Vector3(0.34f, 0.035f, 0.34f);
            Renderer renderizadorLuminaria = luminaria.GetComponent<Renderer>();
            renderizadorLuminaria.sharedMaterial = luzLigada;
            Object.DestroyImmediate(luminaria.GetComponent<Collider>());

            luzQuarto.enabled = true;
            InterruptorLuzInteragivel interacao = desafio.AddComponent<InterruptorLuzInteragivel>();
            var dados = new SerializedObject(interacao);
            dados.FindProperty("tecla").objectReferenceValue = tecla.transform;
            SerializedProperty luzes = dados.FindProperty("luzes");
            luzes.arraySize = 1;
            luzes.GetArrayElementAtIndex(0).objectReferenceValue = luzQuarto;
            SerializedProperty renderizadores = dados.FindProperty("luminarias");
            renderizadores.arraySize = 1;
            renderizadores.GetArrayElementAtIndex(0).objectReferenceValue = renderizadorLuminaria;
            dados.FindProperty("materialLigado").objectReferenceValue = luzLigada;
            dados.FindProperty("materialDesligado").objectReferenceValue = luzDesligada;
            dados.FindProperty("exclamacao").objectReferenceValue = exclamacao;
            dados.FindProperty("controlador").objectReferenceValue = controlador;
            dados.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CriarDesafioTelevisao(Transform ambiente, Scene cena, DesafioInicial controlador,
            Material vermelho)
        {
            if (EncontrarRaiz(cena, "Desafio_Televisao") != null)
                return;

            Transform televisao = EncontrarRecursivo(ambiente, "Sala_TV");
            Transform imagemLigada = EncontrarRecursivo(ambiente, "Sala_TV_ImagemLigada");
            if (televisao == null || imagemLigada == null)
                throw new System.InvalidOperationException("A televisão da sala não foi encontrada na cena atual.");

            Material telaDesligada = AssetDatabase.LoadAssetAtPath<Material>($"{MateriaisPath}/TelaTVDesligada.mat");
            if (telaDesligada == null)
                throw new System.InvalidOperationException("O material TelaTVDesligada não foi encontrado.");
            GameObject desafio = new GameObject("Desafio_Televisao");
            desafio.transform.SetParent(televisao, false);

            Transform exclamacao = CriarExclamacao(desafio.transform, vermelho);
            exclamacao.name = "Alerta_Exclamacao_Televisao";
            exclamacao.localPosition = new Vector3(0f, 0.88f, 0f);
            exclamacao.localScale = Vector3.one * 0.65f;

            TelevisaoInteragivel interacao = televisao.gameObject.AddComponent<TelevisaoInteragivel>();
            Renderer[] tela = imagemLigada.GetComponentsInChildren<Renderer>();
            var dados = new SerializedObject(interacao);
            SerializedProperty telaLigada = dados.FindProperty("telaLigada");
            telaLigada.arraySize = tela.Length;
            for (int i = 0; i < tela.Length; i++)
                telaLigada.GetArrayElementAtIndex(i).objectReferenceValue = tela[i];
            dados.FindProperty("materialTelaDesligada").objectReferenceValue = telaDesligada;
            dados.FindProperty("exclamacao").objectReferenceValue = exclamacao;
            dados.FindProperty("controlador").objectReferenceValue = controlador;
            dados.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform CriarExclamacao(Transform pai, Material material)
        {
            var raiz = new GameObject("Alerta_Exclamacao").transform;
            raiz.SetParent(pai, false);
            raiz.localPosition = new Vector3(0f, 1.10f, 0f);
            GameObject barra = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barra.name = "Barra";
            barra.transform.SetParent(raiz, false);
            barra.transform.localPosition = new Vector3(0f, 0.11f, 0f);
            barra.transform.localScale = new Vector3(0.10f, 0.28f, 0.10f);
            barra.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(barra.GetComponent<Collider>());
            GameObject ponto = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ponto.name = "Ponto";
            ponto.transform.SetParent(raiz, false);
            ponto.transform.localPosition = new Vector3(0f, -0.12f, 0f);
            ponto.transform.localScale = Vector3.one * 0.13f;
            ponto.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(ponto.GetComponent<Collider>());
            return raiz;
        }

        private static GameObject CriarAvisoPortaBloqueada(Transform porta, Material material)
        {
            var aviso = new GameObject("AvisoPortaBloqueada");
            aviso.transform.position = porta.position + Vector3.up * 2.65f;
            aviso.transform.rotation = Quaternion.identity;

            GameObject barra = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barra.name = "Bloqueio";
            barra.transform.SetParent(aviso.transform, false);
            barra.transform.localScale = new Vector3(0.56f, 0.14f, 0.14f);
            barra.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(barra.GetComponent<Collider>());

            GameObject ponto = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ponto.name = "Indicador";
            ponto.transform.SetParent(aviso.transform, false);
            ponto.transform.localPosition = new Vector3(0f, -0.22f, 0f);
            ponto.transform.localScale = Vector3.one * 0.17f;
            ponto.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(ponto.GetComponent<Collider>());
            return aviso;
        }

        private static void AtualizarRotuloEconometro(Scene cena)
        {
            GameObject interfaceUi = EncontrarRaiz(cena, "Interface");
            if (interfaceUi == null)
                return;

            Transform econometro = EncontrarRecursivo(interfaceUi.transform, "EconometroAgua");
            if (econometro == null)
                return;

            TMP_Text titulo = econometro.Find("Titulo")?.GetComponent<TMP_Text>();
            TMP_Text valor = econometro.Find("Valor")?.GetComponent<TMP_Text>();
            Image preenchimento = econometro.Find("Trilho/Preenchimento")?.GetComponent<Image>();
            if (titulo != null)
                titulo.text = "ECONÔMETRO";
            if (valor != null)
                valor.text = "0%";
            if (preenchimento != null)
            {
                preenchimento.fillAmount = 0f;
                preenchimento.color = new Color(0.86f, 0.18f, 0.16f);
            }
        }

        private static ReferenciasUI CriarInterface()
        {
            TMP_FontAsset fonte = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            var canvasObjeto = new GameObject("Interface", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObjeto.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            CanvasScaler scaler = canvasObjeto.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            Color painelEscuro = new Color(0.035f, 0.07f, 0.065f, 0.91f);
            Color textoClaro = new Color(0.95f, 0.96f, 0.88f);
            Color destaque = new Color(0.29f, 0.82f, 0.52f);
            GameObject econometro = CriarImagem("EconometroAgua", canvasObjeto.transform,
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-34f, -34f), new Vector2(430f, 132f), painelEscuro);
            CriarTexto("Titulo", econometro.transform, fonte, "ECONÔMETRO", 24f,
                FontStyles.Bold, TextAlignmentOptions.Left, textoClaro,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -12f), new Vector2(-40f, 38f));
            GameObject trilho = CriarImagem("Trilho", econometro.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 23f), new Vector2(-122f, 30f), new Color(0.12f, 0.17f, 0.15f));
            GameObject preenchimento = CriarImagem("Preenchimento", trilho.transform,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
                new Color(0.86f, 0.18f, 0.16f));
            RectTransform rtPreenchimento = preenchimento.GetComponent<RectTransform>();
            rtPreenchimento.offsetMin = new Vector2(3f, 3f);
            rtPreenchimento.offsetMax = new Vector2(-3f, -3f);
            Image imagemPreenchimento = preenchimento.GetComponent<Image>();
            imagemPreenchimento.type = Image.Type.Filled;
            imagemPreenchimento.fillMethod = Image.FillMethod.Horizontal;
            imagemPreenchimento.fillOrigin = 0;
            imagemPreenchimento.fillAmount = 0f;
            TMP_Text valor = CriarTexto("Valor", econometro.transform, fonte, "0%", 30f,
                FontStyles.Bold, TextAlignmentOptions.Center, textoClaro,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-18f, 18f), new Vector2(92f, 52f));

            GameObject objetivo = CriarImagem("AvisoObjetivo", canvasObjeto.transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -28f), new Vector2(720f, 62f), new Color(0.30f, 0.035f, 0.03f, 0.94f));
            CriarTexto("Texto", objetivo.transform, fonte, "ATENÇÃO: FECHE A TORNEIRA DO JARDIM", 25f,
                FontStyles.Bold, TextAlignmentOptions.Center, new Color(1f, 0.78f, 0.68f),
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-28f, -14f));

            GameObject prompt = CriarImagem("PromptInteracao", canvasObjeto.transform,
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-34f, 42f), new Vector2(500f, 76f), painelEscuro);
            TMP_Text textoPrompt = CriarTexto("Texto", prompt.transform, fonte, string.Empty, 27f,
                FontStyles.Bold, TextAlignmentOptions.Center, textoClaro,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-34f, -18f));

            GameObject aviso = CriarImagem("AvisoEducativo", canvasObjeto.transform,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
                new Color(0.01f, 0.025f, 0.023f, 0.78f));
            RectTransform rtAviso = aviso.GetComponent<RectTransform>();
            rtAviso.offsetMin = Vector2.zero;
            rtAviso.offsetMax = Vector2.zero;
            GameObject cartao = CriarImagem("Cartao", aviso.transform,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(900f, 430f), painelEscuro);
            CriarImagem("FaixaSuperior", cartao.transform,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                Vector2.zero, new Vector2(0f, 12f), destaque);
            CriarTexto("Titulo", cartao.transform, fonte, "DESAFIO CONCLUÍDO", 38f,
                FontStyles.Bold, TextAlignmentOptions.Center, destaque,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -48f), new Vector2(-90f, 64f));
            TMP_Text mensagemAviso = CriarTexto("Mensagem", cartao.transform, fonte,
                "Devemos ter o cuidado de fechar as torneiras completamente, pois pequenos fios ainda abertos podem causar um grande desperdício.",
                30f, FontStyles.Normal, TextAlignmentOptions.Center, textoClaro,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -5f), new Vector2(-120f, -170f));
            CriarTexto("Continuar", cartao.transform, fonte, "PRESSIONE  E  PARA CONTINUAR", 24f,
                FontStyles.Bold, TextAlignmentOptions.Center, destaque,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 38f), new Vector2(-100f, 48f));
            prompt.SetActive(false);
            aviso.SetActive(false);
            return new ReferenciasUI
            {
                PainelPrompt = prompt,
                PainelObjetivo = objetivo,
                TextoPrompt = textoPrompt,
                PainelAviso = aviso,
                MensagemAviso = mensagemAviso,
                PreenchimentoEconometro = imagemPreenchimento,
                ValorEconometro = valor
            };
        }

        private static GameObject CriarImagem(string nome, Transform pai, Vector2 ancoraMin, Vector2 ancoraMax,
            Vector2 pivot, Vector2 posicao, Vector2 tamanho, Color cor)
        {
            var objeto = new GameObject(nome, typeof(RectTransform), typeof(Image));
            objeto.transform.SetParent(pai, false);
            RectTransform rt = objeto.GetComponent<RectTransform>();
            rt.anchorMin = ancoraMin;
            rt.anchorMax = ancoraMax;
            rt.pivot = pivot;
            rt.anchoredPosition = posicao;
            rt.sizeDelta = tamanho;
            Image imagem = objeto.GetComponent<Image>();
            imagem.color = cor;
            imagem.raycastTarget = false;
            return objeto;
        }

        private static TMP_Text CriarTexto(string nome, Transform pai, TMP_FontAsset fonte, string conteudo,
            float tamanhoFonte, FontStyles estilo, TextAlignmentOptions alinhamento, Color cor,
            Vector2 ancoraMin, Vector2 ancoraMax, Vector2 pivot, Vector2 posicao, Vector2 tamanho)
        {
            var objeto = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
            objeto.transform.SetParent(pai, false);
            RectTransform rt = objeto.GetComponent<RectTransform>();
            rt.anchorMin = ancoraMin;
            rt.anchorMax = ancoraMax;
            rt.pivot = pivot;
            rt.anchoredPosition = posicao;
            rt.sizeDelta = tamanho;
            TextMeshProUGUI texto = objeto.GetComponent<TextMeshProUGUI>();
            texto.font = fonte;
            texto.text = conteudo;
            texto.fontSize = tamanhoFonte;
            texto.fontStyle = estilo;
            texto.alignment = alinhamento;
            texto.color = cor;
            texto.textWrappingMode = TextWrappingModes.Normal;
            texto.raycastTarget = false;
            texto.outlineWidth = 0.08f;
            texto.outlineColor = new Color(0f, 0f, 0f, 0.65f);
            return texto;
        }

        private static Material ObterOuCriarMaterial(string nome, Color cor, bool transparente)
        {
            if (!Directory.Exists(MateriaisPath))
                Directory.CreateDirectory(MateriaisPath);
            string caminho = $"{MateriaisPath}/{nome}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(caminho);
            if (material == null)
            {
                material = new Material(Shader.Find("Standard")) { name = nome };
                AssetDatabase.CreateAsset(material, caminho);
            }
            material.color = cor;
            material.SetFloat("_Metallic", nome == "Agua" ? 0.15f : 0f);
            material.SetFloat("_Glossiness", nome == "Agua" ? 0.55f : 0.35f);
            if (transparente)
            {
                material.SetFloat("_Mode", 3f);
                material.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
                material.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
                material.SetInt("_ZWrite", 0);
                material.DisableKeyword("_ALPHATEST_ON");
                material.EnableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.renderQueue = 3000;
            }
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Transform EncontrarRecursivo(Transform raiz, string nome)
        {
            foreach (Transform filho in raiz.GetComponentsInChildren<Transform>(true))
                if (filho.name == nome)
                    return filho;
            return null;
        }

        private static GameObject EncontrarRaiz(Scene cena, string nome)
        {
            foreach (GameObject raiz in cena.GetRootGameObjects())
                if (raiz.name == nome)
                    return raiz;
            return null;
        }

        private static T EncontrarComponenteNaCena<T>(Scene cena) where T : Component
        {
            foreach (GameObject raiz in cena.GetRootGameObjects())
            {
                T componente = raiz.GetComponentInChildren<T>(true);
                if (componente != null)
                    return componente;
            }
            return null;
        }

        private static TMP_Text EncontrarTextoNaCena(Scene cena, string nome)
        {
            foreach (GameObject raiz in cena.GetRootGameObjects())
                foreach (TMP_Text texto in raiz.GetComponentsInChildren<TMP_Text>(true))
                    if (texto.name == nome)
                        return texto;
            return null;
        }

        private static Transform EncontrarContendo(Transform raiz, string trecho)
        {
            foreach (Transform filho in raiz.GetComponentsInChildren<Transform>(true))
                if (filho.name.Contains(trecho))
                    return filho;
            return null;
        }
    }
}
