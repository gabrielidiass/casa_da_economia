# Progresso

Plano de execução atual: [Plano de implementação priorizado](#plano-de-implementação-priorizado--26112026). Os registros abaixo preservam o histórico; tarefas abertas não representam funcionalidades concluídas.

## 2026-11-26

- [x] Estrutura de pastas e documentação inicial preparada.
- [x] Ambiente Python com bpy instalado e validado anteriormente.
- [x] Esqueletos dos geradores Blender e SceneBuilder adicionados.
- [x] Repositórios auxiliares preservados.
- [x] Verificado que `docs/enunciado_do_trabalho.pdf` contém o enunciado original (Trabalho II, 3 páginas, incluindo ANEXO I).
- [ ] Confirmar aprovação/publicação do tema já descrito em `docs/tema_do_trabalho.md` e fechar o escopo (ver plano abaixo).
- [ ] Implementar a geração da casa e dos objetos.
- [ ] Implementar a montagem da cena.
- [ ] Abrir e validar o projeto raiz no Unity.

### Visual Studio Editor

- [x] Instalado `com.unity.ide.visualstudio` 2.0.29 pelo Package Manager a partir de `Packages/manifest.json`; resolução registrada em `Packages/packages-lock.json`.
- [x] Validado com Unity 6000.0.50f1 instalado: abertura em batch mode, download do pacote e compilação sem erros C#. Geradas `Unity.VisualStudio.Editor.dll` e `Assembly-CSharp-Editor.dll`; processo finalizado com código 0.
- O Unity adicionou automaticamente `com.unity.toolchain.linux-x86_64` 2.0.11 e seus sysroots durante a primeira importação.
- Log da validação: `/tmp/casa-economia-package-install.log` (temporário). A primeira tentativa no sandbox foi interrompida por restrições de licença/escrita; a execução fora do sandbox concluiu.
- [ ] Validar a integração no editor de código aberto. Se o aviso continuar, reabrir o projeto no Unity e o editor de código. A validação visual do jogo permanece pendente.

### Transcrição do enunciado

- [x] Transcrição integral salva em `docs/enunciado_do_trabalho.md`, preservando a redação original e a coluna Desenvolvimento em branco nos 13 itens do ANEXO I.
- [x] Conferidas visualmente as três páginas do PDF, incluindo o texto do logotipo institucional. Comparação automatizada confirmou a preservação de todas as palavras e pontuação extraídas do PDF, desconsiderando formatação e ordem dos números na tabela.
- Alteração apenas documental; compilação Unity não aplicável. Nenhuma operação manual pendente para a transcrição.

### Recursos do professor

- [x] Movidos 27 modelos/texturas de `models_professor` para `Assets/Models/Professor`.
- [x] Movidos 5 scripts de `scripts_professor` e `scripts_desafios_professor` para `Assets/Scripts/Professor`. Pastas de origem vazias removidas.
- [x] Integridade dos 32 arquivos confirmada por SHA-256 antes e depois da movimentação; conteúdo original preservado.
- Backup anterior à movimentação: `/tmp/casa-professor-bhr6llo4/originais.tar.gz`; mapa de origem/destino em `movimentos.json` na mesma pasta. Para desfazer apenas a organização, devolver os arquivos aos caminhos desse mapa.
- [x] Executada verificação em batch mode com Unity 6000.0.50f1 via `unity run`; log em `/tmp/casa-professor-import.log`.
- [ ] Compilação bloqueada por dependências ausentes: Unity UI/TextMeshPro e módulos integrados Physics, Animation e UI. Habilitar/instalar esses pacotes pelo Package Manager e repetir a compilação antes de utilizar os scripts. Nenhum pacote do projeto foi alterado nesta organização.
- [ ] Validar os modelos e configurar as referências dos scripts nas cenas. A movimentação não comprova funcionamento em jogo.

### Revisão documental das ideias do jogo

- [x] Em 26/11/2026, lidos AGENTS.md, enunciado completo com os 13 critérios do ANEXO I, ideias do jogo, tema, ideias de arquitetura e este registro de progresso.
- [x] Inspecionados geradores Blender, SceneBuilder, cinco scripts do professor, modelos/texturas, pastas de cenas/prefabs, manifesto e configurações do projeto. Separados arquivos disponíveis, esqueletos e funcionalidades ainda não integradas/verificadas.
- [x] Conferida versão declarada Unity 6000.0.50f1 e presença da instalação local; consulta ao bpy da `.venv` retornou 5.3.0.
- [x] Complementado `docs/ideias_jogo.md` com propostas de ciclo, regras, quatro desafios internos e tutorial de entrada, economômetros didáticos, menus/visitante, modelagem, dois candidatos a recursos adicionais, cobertura dos 13 critérios, prioridades e roteiro de 15 minutos. Corrigida a ambiguidade da torneira e registradas divergências entre documentos.
- [x] Revisão documental de cobertura e consistência: quatro cômodos, dois desafios por recurso, índices 20 → 60 → 100 e faixas sem lacunas; explicitado que a faixa laranja não ocorre no percurso mínimo sugerido. Conferidos os 13 itens e o prazo de 03/12/2026 às 12h.
- Alterados somente `docs/ideias_jogo.md` e este `PROGRESS.md`. Nenhum script, modelo, pacote ou configuração implementado/alterado; nenhuma funcionalidade marcada como concluída nesta revisão.
- Compilação, build e Play Mode não executados: alteração exclusivamente documental. O último bloqueio de compilação registrado acima continua pendente de correção e nova verificação.
- [ ] Autor aprovar regras, desafios, objetos, pesos/faixas, comportamento do visitante e escopo mínimo sugerido.
- [ ] Confirmar com o professor se Particle System e áudio espacial 3D não foram abordados em aula e são aceitos como os dois recursos adicionais; confirmar data da apresentação.
- [ ] Selecionar recursos externos e verificar origens/licenças; realizar posteriormente as verificações funcionais e visuais listadas no documento antes de preencher o ANEXO I.

## Plano de implementação priorizado — 26/11/2026

### Base e limites deste planejamento

- [x] Reanalisados o enunciado e os 13 critérios do ANEXO I, o tema, as ideias do jogo e de arquitetura, além das instruções de AGENTS.md.
- [x] Conferidos `ProjectVersion.txt`, manifesto, lockfile, arquivos `package.json` do cache local, configurações de entrada/renderização, geradores, SceneBuilder e ausência de cenas/Starter Assets na raiz.
- Tema: **Casa da Economia — uso consciente de água e energia**, com explicações curtas e mudanças visuais após escolhas educativas.
- Escopo preservado: uma casa ultra low-poly com sala, cozinha, banheiro e quarto; primeira pessoa com Starter Assets; Unity UI; partidas inicialmente de 5 minutos; visitante sem cronômetro; economômetros didáticos e exclamações.
- Detalhes de `docs/ideias_jogo.md` continuam como propostas: E0 + quatro desafios fixos, torneira/TV/luminária como objetos autorais, índices 20 → 60 → 100, pausa durante perguntas e visitante com bloqueio inicial. Planejar sua implementação não significa aprovação dessas regras.
- **Prioridade A:** requisitos obrigatórios e dependências que os viabilizam. **Prioridade B:** funcionalidades próprias do jogo já solicitadas, implementadas depois da base obrigatória. **Prioridade C:** melhorias opcionais, somente após validação de A e B. Os dois recursos novos são prioridade A, mesmo com escolha ainda pendente.
- Prazo de entrega: **03/12/2026 às 12h, America/Sao_Paulo**. Trabalho individual; apresentação obrigatória de 15 minutos em 26/11 ou 03/12, conforme a data do autor, ainda a confirmar. Planejamento abaixo pressupõe apresentação em 03/12.

### Inventário técnico verificado nesta revisão

| Componente | Estado observado | Consequência para o plano |
| --- | --- | --- |
| Unity | Raiz declara `6000.0.50f1 (f1ef1dca8bff)`; executável presente em `/home/gabi/Unity/Hub/Editor/6000.0.50f1/Editor/Unity`. | Usar exatamente essa versão; a presença do binário não comprova abertura/execução nesta revisão. |
| `com.unity.ide.visualstudio` | 2.0.29; dependência direta, lockfile e cache. | Integração do editor de código disponível como pacote; funcionamento visual ainda pendente. |
| `com.unity.toolchain.linux-x86_64` | 2.0.11; dependência direta, lockfile e cache. | Toolchain disponível; não equivale a build do jogo validada. |
| `com.unity.sysroot` | 2.0.10; dependência transitiva, lockfile e cache. | Manter resolução existente. |
| `com.unity.sysroot.linux-x86_64` | 2.0.9; dependência transitiva, lockfile e cache. | Manter resolução existente. |
| UI e física/animação | Unity UI/TextMeshPro e módulos necessários não constam no manifesto/lockfile inspecionados; há bloqueio de compilação anterior registrado neste arquivo. | Corrigir dependências primeiro e repetir compilação. Não tratar o sucesso anterior à importação dos scripts como estado atual. |
| Starter Assets e entrada | Nenhum Starter Assets localizado em `Assets`; Input System não consta no lockfile; `activeInputHandler: 0`. | Importar edição First Person compatível e configurar suas dependências/entrada, inclusive a entrada da UI. |
| Renderização | `m_CustomRenderPipeline: {fileID: 0}`; nenhum pacote URP no inventário. | Não presumir URP configurado. Verificar materiais e requisitos da edição de Starter Assets escolhida antes de decidir qualquer mudança de pipeline. |
| Conteúdo | Nenhuma cena `.unity` em `Assets`; lista de cenas de build vazia; geradores bpy e SceneBuilder apenas emitem mensagens. | Modelagem autoral, cena e integração ainda por desenvolver. Os cinco scripts do professor são referências, não funcionalidades verificadas do jogo. |
| MCP e auxiliares | MCP/Pipeline não aparecem como pacotes da raiz; `Unity-MCP/` é projeto separado. | Integrações de assistente são opcionais de desenvolvimento, não requisito acadêmico nem prioridade sobre o jogo. Não copiar configurações da versão auxiliar. |

A inspeção de pacotes foi feita pelos arquivos locais, sem consulta ao Package Manager em execução. Não foram instalados pacotes, iniciados builds ou executadas compilações nesta etapa de planejamento.

### A0 — Fechar dependências e decisões críticas (26–27/11)

Dependência: nenhuma. Saída esperada: base compilável e escolhas suficientes para iniciar a produção, sem ampliar o escopo.

- [ ] **A0.1 — Tema e decisões:** confirmar publicação/aprovação no Moodle (o prazo original era 12/11), data de apresentação, quatro desafios, três objetos e regras propostas; registrar decisões sem reescrever o histórico como aprovação presumida. Harmonizar posteriormente `Tema.txt`, tema e README, incluindo o banheiro e o estado real do projeto.
- [ ] **A0.2 — Recursos novos:** confirmar com o professor se Particle System e áudio espacial 3D atendem ao requisito de dois recursos não abordados em aula. Se não atenderem, definir dois substitutos de baixo esforço antes de integrar efeitos. Registrar a confirmação; não contar dois usos da mesma técnica como dois recursos.
- [ ] **A0.3 — Recuperar compilação:** abrir a raiz em 6000.0.50f1, inspecionar os erros atuais e resolver pelo Package Manager as dependências de Unity UI/TextMeshPro e módulos Physics, Animation e UI apontadas pelos scripts. Conferir versões compatíveis antes de instalar; não remover ou modificar exemplos de terceiros apenas para ocultar erros.
- [ ] **A0.4 — Navegação:** selecionar/importar Starter Assets First Person compatível, verificar dependências declaradas pela edição escolhida (entrada e câmera), configurar input e materiais. Não instalar versões de Cinemachine/URP por suposição; não substituir Starter Assets por controlador próprio.
- [ ] **A0.5 — Módulos do cenário:** verificar/habilitar apenas o necessário para terreno, colisões e os dois recursos escolhidos. Registrar versões efetivamente resolvidas no progresso após instalação.
- [ ] **A0.6 — Aceite:** compilar sem erros C# e registrar log/resultado; abrir uma cena de teste simples, verificar movimento, olhar e clique em botão Unity UI sem conflito entre cursor e câmera. A cena de teste não precisa integrar a entrega.

Operações manuais possíveis: confirmar recursos/data com o professor; acessar My Assets para obter Starter Assets, se exigido; autorizar/reabrir o Editor quando a configuração de entrada solicitar; conferir visualmente UI e navegação. Definir também plataforma da apresentação e suporte de build necessário, sem presumir que a toolchain Linux cobre outro sistema.

### A1 — Modelagem autoral e recursos externos (27–29/11)

Dependências: A0.1 para escolhas de conteúdo; verificar versão do bpy antes de usar APIs. Pode avançar enquanto a base Unity é preparada.

- [ ] **A1.1 — Casa:** implementar `Blender/gerar_casa.py` com bpy: quatro cômodos, paredes/piso/teto, vãos reais de portas e janelas, pelo menos duas portas com folhas e pivôs separados. Validar passagem da cápsula prevista e proporções internas.
- [ ] **A1.2 — Três objetos adicionais:** implementar `Blender/gerar_objetos.py`; candidatos são torneira, TV e luminária, sujeitos à confirmação. Preservar comandos/interruptores móveis e UV; duplicar uma torneira não conta como segundo objeto autoral.
- [ ] **A1.3 — Texturas:** aplicar papel de parede e realizar UV na casa e nos objetos. Conferir padrão em paredes de diferentes dimensões, cantos, aberturas e superfícies dos objetos, sem esticamento/desalinhamento.
- [ ] **A1.4 — Arquivos:** salvar fontes `.blend` e exportar todos os modelos autorais em FBX; verificar escala, orientação, pivôs e materiais na importação. Manter scripts de geração legíveis para explicar na apresentação.
- [ ] **A1.5 — Modelos da Internet:** obter poucos móveis adequados aos cômodos, registrar URL/autor/licença e distinguir autoria própria de conteúdo externo. Recursos do professor só atendem à origem exigida quando essa origem estiver comprovada.
- [ ] **A1.6 — Aceite:** abrir `.blend` para mostrar casa, três objetos e UV; importar FBX na raiz e conferir visualmente o resultado. Registrar arquivos e evidências para os itens 2–6, sem marcar concluído apenas porque o gerador executou.

### A2 — Cena única navegável e cercada (28–29/11)

Dependências: A0.6 e A1 para modelos definitivos; prototipar a navegação com formas simples enquanto os FBX ficam prontos.

- [ ] **A2.1 — Automação:** implementar `Assets/Scripts/Editor/SceneBuilder.cs` usando UnityEditor para montar/salvar uma cena própria. Evitar sobrescrever alterações manuais sem indicação; repetir a montagem não deve duplicar componentes/objetos.
- [ ] **A2.2 — Composição:** inserir casa, objetos autorais e modelos externos, luz, terreno cercado por muros e ponto inicial no quintal. Cada cena jogável deve manter a delimitação; preferir uma só cena com menus em Canvas.
- [ ] **A2.3 — Física:** configurar colliders de paredes, piso, muros, portas e objetos; manter volumes de trigger separados das barreiras físicas. Impedir entrada por paredes/janelas e fuga do terreno, inclusive por saltos.
- [ ] **A2.4 — Jogador:** integrar prefab do Starter Assets, câmera e entrada configurada; verificar passagem por todas as portas e cômodos sem prender a cápsula.
- [ ] **A2.5 — Aceite:** caminhar por toda a cena, testar limites/colisões, confirmar origem dos modelos e salvar a cena na lista de build. Reabrir e conferir referências persistidas.

### A3 — Interações educativas e interface obrigatória (29–30/11)

Dependência: A2 e base de UI validada. Construir uma interação completa antes de replicar conteúdo. Scripts próprios pequenos, sem framework; preservar scripts do professor.

- [ ] **A3.1 — Unity UI:** criar Canvas, textos, dois botões de alternativa, feedback e fechar/tentar novamente; conectar referências e eventos por C#. Proximidade via trigger habilita a interação; painel aberto libera cursor e suspende movimento/olhar.
- [ ] **A3.2 — Acesso à casa:** implementar desafio de entrada relacionado ao tema e estado de liberação. Antes do acerto, collider impede acesso; erro mantém bloqueio; acerto permite abrir a porta. Demonstrar trigger, referências, erro e acerto em jogo.
- [ ] **A3.3 — Portas:** implementar abrir e fechar por interação para porta principal e uma porta interna, com pivô correto. A principal respeita a liberação; evitar fechar sobre o jogador e contornar o bloqueio repetindo a interação.
- [ ] **A3.4 — Animação geométrica:** acerto em desperdício aciona rotação do comando da torneira ou outra transformação claramente visível. Apresentar o C# que controla a transformação; desligar a água sozinho não demonstra este critério.
- [ ] **A3.5 — Conteúdo educativo:** implementar poucos desperdícios de água e energia com situações inequívocas, duas alternativas, explicação após erro/acerto e mudança visual. Candidatos E0/C1/B1/S1/Q1 estão em `docs/ideias_jogo.md`; confirmar textos antes de fixá-los.
- [ ] **A3.6 — Menus:** implementar início, pausa/continuar e saída; controle único de pausa evita que pergunta e menu retomem o jogo incorretamente. Demonstrar scripts e elementos UI, além do funcionamento.
- [ ] **A3.7 — Aceite:** executar bloqueio → erro → nova tentativa → acerto → entrada → abrir/fechar porta → desafio → animação e feedback. Testar reentrada no trigger e impedir reaplicação de acerto. Compilar após cada pequena alteração de C# e registrar resultado.

### A4 — Dois recursos adicionais obrigatórios (até 01/12)

Dependências: confirmação em A0.2 e interação funcionando em A3. Não adiar a escolha para a véspera.

- [ ] **A4.1 — Primeiro recurso:** implementar o primeiro recurso confirmado, conectado a um desperdício; candidato: partículas simples de água que cessam ao acertar.
- [ ] **A4.2 — Segundo recurso:** implementar recurso distinto confirmado; candidato: áudio espacial da água, localizável por proximidade e interrompido ao resolver. Registrar licença do som usado.
- [ ] **A4.3 — Aceite:** demonstrar separadamente componentes/configurações e comportamento dos dois recursos no Editor e em jogo. Verificar pausa, retomada e reinício. Registrar por que cada um atende ao item 7; nenhuma confirmação presumida.

### B1 — Ciclo completo e identidade do jogo (até 01/12)

Dependência: A3; integrar A4 sem duplicar sistemas. Estes itens preservam a proposta do jogo, mas cronômetro, barras e visitante não substituem nenhum requisito obrigatório do enunciado.

- [ ] **B1.1 — Partida:** implementar início, exploração, progresso, vitória e fim do tempo, com duração inicial de 300 segundos; definir quando relógio começa e se pausa nas perguntas conforme decisão registrada.
- [ ] **B1.2 — Desafios:** sinalizar com exclamações; usar quatro posições fixas na proposta mínima. Não reativar resolvidos nem premiar o mesmo acerto duas vezes. Mostrar objetivo e quantidade resolvida.
- [ ] **B1.3 — Economômetros:** implementar água e energia no canto superior direito, com número/texto e quatro cores. Usar somente índices didáticos; não inventar litros, kWh ou dinheiro. Confirmar pesos/faixas, inclusive se laranja precisa aparecer naturalmente no percurso mínimo.
- [ ] **B1.4 — Visitante:** disponibilizar abaixo de Iniciar partida, sem cronômetro, permitindo perguntas, portas, efeitos e demonstração educativa; confirmar a regra de bloqueio inicial e permitir reiniciar a visita.
- [ ] **B1.5 — Reinício/retorno:** restaurar jogador, portas, desafios, efeitos, índices, tempo, cursor e pausa ao reiniciar; separar Menu inicial de Sair. Não deixar estado da partida anterior na nova execução.
- [ ] **B1.6 — Aceite:** testar vitória, timeout, erro/tentativa, pausa durante pergunta, reinício após vitória/timeout e troca para visitante. Verificar índices nas resoluções em ordens distintas. Restaurar 300 segundos após qualquer teste acelerado.

### A5 — Validação, apresentação e entrega (02/12 e manhã de 03/12)

Dependências: A0–A4 e B1. Não acrescentar opcionais enquanto existir falha que comprometa critérios obrigatórios.

- [ ] **A5.1 — Compilação e execução:** registrar compilação final sem erros, teste em Play Mode e build na plataforma da apresentação. Conferir movimento, UI, fontes, materiais, áudio, colisões e fechamento pelo botão Sair no executável.
- [ ] **A5.2 — Auditoria dos 13 critérios:** executar a matriz abaixo; associar cada item a arquivo, objeto e demonstração reproduzível. Não confundir existência de código com funcionamento integrado.
- [ ] **A5.3 — Ensaio:** preparar Blender, Unity e scripts; ensaiar 15 minutos usando o roteiro de `docs/ideias_jogo.md`. Identificar verbalmente cada item do ANEXO I e declarar explicitamente os não desenvolvidos ao final. Visitante facilita a exposição, mas não prova sozinho o cronômetro.
- [ ] **A5.4 — Pacote:** preparar projeto Unity com Assets e respectivos `.meta`, Packages, ProjectSettings, fontes Blender/scripts e documentação necessários para reprodução. Não incluir caches, ambientes locais ou projetos auxiliares alheios à entrega. Verificar abertura/importação em uma cópia limpa com Unity 6000.0.50f1 e recursos acessíveis.
- [ ] **A5.5 — Tabela:** preencher cópia do ANEXO I com apenas “Completo” ou “Não realizado”, conforme validações reais. Manter os 13 itens e não usar o plano como comprovação.
- [ ] **A5.6 — Entrega manual no Moodle:** disponibilizar link de download, verificar permissão de acesso e enviar link do projeto e tabela até **03/12/2026 às 12h**. Registrar confirmação da entrega; link criado não comprova envio no Moodle.

### Matriz de cobertura obrigatória

Todas as linhas abaixo são **pendentes de demonstração**. IDs remetem às tarefas acima; o enunciado original continua sendo a referência integral.

| ANEXO I | Critério | Tarefas | Evidência de aceite |
| --- | --- | --- | --- |
| 1 | Tema e objetivos educativos | A0.1, A3.5, A5.3 | Explicar hábitos ensinados e mostrar exemplo coerente. |
| 2 | Casa construída no Blender | A1.1, A1.6 | Casa autoral aberta no Blender, com cômodos e aberturas. |
| 3 | Papel de parede nos cômodos | A1.3, A1.6 | Textura aplicada e UV visível. |
| 4 | Três objetos adicionais autorais | A1.2, A1.6 | Três modelos distintos mostrados no Blender. |
| 5 | Mapeamento adequado das texturas | A1.3–A1.6 | Inspeção sem esticamento/desalinhamento em casa e objetos. |
| 6 | Cena, modelos importados/baixados e terreno cercado | A1.4–A1.5, A2 | Hierarquia/composição no Editor, origens dos modelos e limites da navegação. |
| 7 | Dois recursos novos do Unity | A0.2, A4 | Confirmação de novidade nas aulas e demonstração dos dois recursos distintos. |
| 8 | Scripts dos menus e funcionamento | A3.6, A5.1 | C#, Canvas/botões e início/pausa/retomada/saída funcionando. |
| 9 | Objetivos educacionais no modo jogo | A3.5, B1, A5.3 | Resolver desperdícios de água e energia e mostrar aprendizado/feedback. |
| 10 | Restrição de acesso com desafio | A3.1–A3.2 | Script, trigger e barreira; bloqueio antes e acesso depois do acerto. |
| 11 | Abertura/fechamento de portas | A3.3 | Script/referências e movimento das portas nos dois sentidos. |
| 12 | Animação com transformação geométrica | A3.4 | C# e rotação/translação/escala acionada em jogo. |
| 13 | Scripts de interação com Unity UI | A3.1, B1.3, A5.2 | Respostas/feedback e indicadores atualizados pela interação. |

Requisitos do corpo do enunciado também cobertos: versão exata (A0), três ou mais cômodos e mobiliário condizente (A1/A2), vãos e pelo menos duas portas (A1.1), FBX de todos os modelos autorais (A1.4), Starter Assets em primeira pessoa (A0.4/A2.4), colliders (A2.3), triggers (A3), trabalho individual, apresentação e envio dos dois entregáveis (A5). Nenhum desses pontos deve ser omitido por não ter linha exclusiva no ANEXO I.

### C — Melhorias opcionais e controle de escopo

- [ ] Somente após A e B validados: decoração adicional, acabamento de barras/sons, perguntas extras ou surgimento por etapas.
- Não planejar outras casas, inventário, IA, ranking, contas, simulação real de consumo ou migração de versão do Unity.
- Se houver atraso, cortar primeiro os opcionais e simplificar acabamento; manter todos os requisitos obrigatórios. Registrar honestamente qualquer item que não puder ser entregue.

### Verificação deste plano

- [x] Conferida cobertura dos 13 critérios e dos requisitos adicionais do corpo do enunciado, com dependências e evidências de aceite.
- [x] Inventário separado entre pacotes locais verificados, necessidades de instalação e recursos apenas propostos.
- [x] Preservado o histórico; corrigida apenas a pendência genérica do tema para reconhecer que o texto já existe, sem presumir aprovação/publicação.
- Alteração desta etapa restrita a `PROGRESS.md`; nenhum pacote, script, modelo, cena ou configuração modificado. Compilação/build/Play Mode não executados, pois o trabalho realizado foi de inspeção e planejamento documental.
