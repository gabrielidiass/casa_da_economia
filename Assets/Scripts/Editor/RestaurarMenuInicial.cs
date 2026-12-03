using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using TMPro.EditorUtilities;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CasaDaEconomia.Editor
{
    public static class RestaurarMenuInicial
    {
        private const string CenaPath = "Assets/Scenes/CasaDaEconomia.unity";
        private const string MarcadorPath = "Temp/refazer-menu-inicial.once";
        private const string ResultadoPath = "Temp/refazer-menu-inicial.result.txt";
        private const string FontePath = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

        private static readonly Color Fundo = new Color(0.018f, 0.055f, 0.052f, 0.94f);
        private static readonly Color Painel = new Color(0.045f, 0.13f, 0.115f, 0.98f);
        private static readonly Color Destaque = new Color(0.31f, 0.84f, 0.53f);
        private static readonly Color Texto = new Color(0.95f, 0.97f, 0.90f);
        private static readonly Color TextoSecundario = new Color(0.78f, 0.86f, 0.80f);

        [InitializeOnLoadMethod]
        private static void AgendarExecucaoUnica()
        {
            if (File.Exists(MarcadorPath))
                EditorApplication.delayCall += ExecutarPeloMarcador;
        }

        [MenuItem("Tools/Casa da Economia/Refazer menu inicial")]
        public static void RefazerMenuInicial()
        {
            Scene cena = SceneManager.GetActiveScene();
            if (!cena.IsValid() || !string.Equals(cena.path, CenaPath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"A cena ativa deve ser {CenaPath}.");

            bool cenaEstavaSuja = cena.isDirty;
            Dictionary<string, string> protegidosAntes = CapturarTransformacoesProtegidas(cena);
            TMP_FontAsset fonte = GarantirFonteTmp();

            GameObject raiz = EncontrarRaizExata(cena, "MenuInicial");
            if (raiz == null)
            {
                raiz = new GameObject("MenuInicial", typeof(RectTransform));
                Undo.RegisterCreatedObjectUndo(raiz, "Refazer menu inicial");
                SceneManager.MoveGameObjectToScene(raiz, cena);
            }
            else
            {
                Undo.RegisterFullObjectHierarchyUndo(raiz, "Refazer menu inicial");
            }

            RectTransform raizRt = GarantirComponente<RectTransform>(raiz);
            ConfigurarRect(raizRt, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            raizRt.localPosition = Vector3.zero;
            raizRt.localRotation = Quaternion.identity;
            raizRt.localScale = Vector3.one;

            Canvas canvas = GarantirComponente<Canvas>(raiz);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 100;
            EditorUtility.SetDirty(canvas);

            CanvasScaler scaler = GarantirComponente<CanvasScaler>(raiz);
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            EditorUtility.SetDirty(scaler);
            GarantirComponente<GraphicRaycaster>(raiz);

            GameObject fundo = ObterOuCriarImagem("Fundo", raiz.transform, Fundo,
                Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            GameObject cartao = ObterOuCriarImagem("Cartao", fundo.transform, Painel,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(1060f, 670f));
            ObterOuCriarImagem("FaixaSuperior", cartao.transform, Destaque,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f),
                Vector2.zero, new Vector2(0f, 12f));

            ObterOuCriarTexto("Titulo", cartao.transform, fonte, "CASA DA ECONOMIA", 59f,
                FontStyles.Bold, Texto, TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -102f), new Vector2(900f, 82f));
            ObterOuCriarTexto("Descricao", cartao.transform, fonte,
                "Resolva desafios para evitar desperdício de água e eletricidade na sua residência.\n\n" +
                "A cada desafio resolvido você acumula mais atitudes de economia no seu econômetro.\n\n" +
                "Elimine pontos de desperdício na sua casa para ganhar o jogo!", 29f,
                FontStyles.Normal, TextoSecundario, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f), new Vector2(870f, 330f));
            ObterOuCriarTexto("Iniciar", cartao.transform, fonte, "APERTE  E  PARA JOGAR", 30f,
                FontStyles.Bold, Destaque, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 68f), new Vector2(720f, 52f));

            CasaDaEconomia.MenuInicial controlador = GarantirComponente<CasaDaEconomia.MenuInicial>(raiz);
            GameObject jogador = EncontrarRaizExata(cena, "Jogador");
            SerializedObject dados = new SerializedObject(controlador);
            dados.FindProperty("painelMenu").objectReferenceValue = fundo;
            dados.FindProperty("jogador").objectReferenceValue = jogador != null ? jogador.GetComponent<JogadorPrimeiraPessoa>() : null;
            dados.ApplyModifiedPropertiesWithoutUndo();

            raiz.SetActive(true);
            EditorUtility.SetDirty(raiz);
            EditorSceneManager.MarkSceneDirty(cena);

            Dictionary<string, string> protegidosDepois = CapturarTransformacoesProtegidas(cena);
            VerificarProtegidos(protegidosAntes, protegidosDepois);
            if (!EditorSceneManager.SaveScene(cena))
                throw new IOException("O Unity não conseguiu salvar a cena após restaurar o menu.");
            AssetDatabase.SaveAssets();

            File.WriteAllText(ResultadoPath,
                $"SUCESSO\nCena: {CenaPath}\nCena estava suja: {cenaEstavaSuja}\n" +
                "Objeto restaurado: MenuInicial/Fundo/Cartao\nObjetos protegidos alterados: 0\n");
            Debug.Log("Menu inicial restaurado sem modificar objetos fora de MenuInicial.");
        }

        private static void ExecutarPeloMarcador()
        {
            try
            {
                RefazerMenuInicial();
                File.Delete(MarcadorPath);
            }
            catch (Exception excecao)
            {
                File.WriteAllText(ResultadoPath, "ERRO\n" + excecao);
                Debug.LogException(excecao);
            }
        }

        private static TMP_FontAsset GarantirFonteTmp()
        {
            TMP_FontAsset fonte = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontePath);
            if (fonte != null)
                return fonte;

            string pacote = Path.Combine(EditorApplication.applicationContentsPath,
                "Resources/PackageManager/BuiltInPackages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage");
            if (!File.Exists(pacote))
                throw new FileNotFoundException("O pacote oficial de recursos do TextMesh Pro não foi encontrado.", pacote);

            AssetDatabase.ImportPackage(pacote, false);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            fonte = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontePath);
            if (fonte == null)
                throw new InvalidOperationException("Não foi possível importar a fonte oficial do TextMesh Pro.");
            return fonte;
        }

        private static T GarantirComponente<T>(GameObject objeto) where T : Component
        {
            T componente = objeto.GetComponent<T>();
            return componente != null ? componente : Undo.AddComponent<T>(objeto);
        }

        private static GameObject ObterOuCriarImagem(string nome, Transform pai, Color cor,
            Vector2 ancoraMin, Vector2 ancoraMax, Vector2 pivot, Vector2 posicao, Vector2 tamanho)
        {
            Transform existente = pai.Find(nome);
            GameObject objeto;
            if (existente == null)
            {
                objeto = new GameObject(nome, typeof(RectTransform));
                Undo.RegisterCreatedObjectUndo(objeto, "Refazer menu inicial");
                Undo.SetTransformParent(objeto.transform, pai, "Refazer menu inicial");
            }
            else
            {
                objeto = existente.gameObject;
            }

            RectTransform rt = GarantirComponente<RectTransform>(objeto);
            ConfigurarRect(rt, ancoraMin, ancoraMax, pivot, posicao, tamanho);
            Image imagem = GarantirComponente<Image>(objeto);
            imagem.color = cor;
            imagem.raycastTarget = false;
            EditorUtility.SetDirty(imagem);
            return objeto;
        }

        private static TextMeshProUGUI ObterOuCriarTexto(string nome, Transform pai, TMP_FontAsset fonte,
            string conteudo, float tamanhoFonte, FontStyles estilo, Color cor, TextAlignmentOptions alinhamento,
            Vector2 ancoraMin, Vector2 ancoraMax, Vector2 pivot, Vector2 posicao, Vector2 tamanho)
        {
            Transform existente = pai.Find(nome);
            GameObject objeto;
            if (existente == null)
            {
                objeto = new GameObject(nome, typeof(RectTransform));
                Undo.RegisterCreatedObjectUndo(objeto, "Refazer menu inicial");
                Undo.SetTransformParent(objeto.transform, pai, "Refazer menu inicial");
            }
            else
            {
                objeto = existente.gameObject;
            }

            RectTransform rt = GarantirComponente<RectTransform>(objeto);
            ConfigurarRect(rt, ancoraMin, ancoraMax, pivot, posicao, tamanho);
            TextMeshProUGUI texto = GarantirComponente<TextMeshProUGUI>(objeto);
            texto.font = fonte;
            texto.text = conteudo;
            texto.fontSize = tamanhoFonte;
            texto.fontStyle = estilo;
            texto.alignment = alinhamento;
            texto.color = cor;
            texto.textWrappingMode = TextWrappingModes.Normal;
            texto.raycastTarget = false;
            texto.outlineWidth = 0.09f;
            texto.outlineColor = new Color(0f, 0f, 0f, 0.65f);
            EditorUtility.SetDirty(texto);
            return texto;
        }

        private static void ConfigurarRect(RectTransform rt, Vector2 ancoraMin, Vector2 ancoraMax,
            Vector2 pivot, Vector2 posicao, Vector2 tamanho)
        {
            rt.anchorMin = ancoraMin;
            rt.anchorMax = ancoraMax;
            rt.pivot = pivot;
            rt.anchoredPosition = posicao;
            rt.sizeDelta = tamanho;
            rt.localRotation = Quaternion.identity;
            rt.localScale = Vector3.one;
            EditorUtility.SetDirty(rt);
        }

        private static GameObject EncontrarRaizExata(Scene cena, string nome)
        {
            GameObject encontrado = null;
            foreach (GameObject raiz in cena.GetRootGameObjects())
            {
                if (!string.Equals(raiz.name, nome, StringComparison.Ordinal))
                    continue;
                if (encontrado != null)
                    throw new InvalidOperationException($"Há mais de uma raiz chamada {nome}.");
                encontrado = raiz;
            }
            return encontrado;
        }

        private static Dictionary<string, string> CapturarTransformacoesProtegidas(Scene cena)
        {
            var resultado = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (GameObject raiz in cena.GetRootGameObjects())
            {
                if (raiz.name == "MenuInicial")
                    continue;
                CapturarTransformacao(raiz.transform, raiz.name, resultado);
            }
            return resultado;
        }

        private static void CapturarTransformacao(Transform atual, string caminho,
            Dictionary<string, string> resultado)
        {
            resultado[caminho] = $"{atual.localPosition:R}|{atual.localRotation:R}|{atual.localScale:R}|{atual.gameObject.activeSelf}";
            for (int i = 0; i < atual.childCount; i++)
            {
                Transform filho = atual.GetChild(i);
                CapturarTransformacao(filho, caminho + "/" + filho.name + "#" + i, resultado);
            }
        }

        private static void VerificarProtegidos(Dictionary<string, string> antes,
            Dictionary<string, string> depois)
        {
            if (antes.Count != depois.Count)
                throw new InvalidOperationException("A quantidade de objetos protegidos mudou durante a restauração.");
            foreach (KeyValuePair<string, string> item in antes)
            {
                if (!depois.TryGetValue(item.Key, out string valor) || valor != item.Value)
                    throw new InvalidOperationException("Objeto protegido alterado: " + item.Key);
            }
        }
    }
}
