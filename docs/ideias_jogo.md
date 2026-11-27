# Ideias do jogo — Casa da Economia

Revisão documental: 26/11/2026. Base: `AGENTS.md`, `docs/enunciado_do_trabalho.md` (incluindo os 13 critérios do ANEXO I), `docs/tema_do_trabalho.md`, `docs/ideias_arquitetura.md`, `PROGRESS.md` e inspeção dos arquivos da raiz.

**Status:** as ideias originais abaixo são preservadas; as regras, valores, desafios e prioridades detalhados nas seções seguintes são **novas sugestões, ainda sujeitas à aprovação**. Este documento não comprova implementação nem preenche a avaliação final do ANEXO I.

## 1. Ideias existentes preservadas e esclarecidas

- Jogo educacional em primeira pessoa, com estética **ultra low-poly**.
- Uma casa com **cozinha, banheiro, sala e quarto**.
- Partidas inicialmente de **5 minutos**, para testar o desenvolvimento.
- Menu inicial com **Iniciar partida** e, abaixo, **Visitante**. Visitante não tem cronômetro e serve para apresentar o cenário e as interações.
- Menu acessível por **Esc**, com pausa, reinício e saída; **Sair** fecha o jogo.
- Duas barrinhas no canto superior direito: economômetro de água e, abaixo, de energia elétrica. Usam verde, amarelo, laranja e vermelho conforme os desafios surgem ou são resolvidos.
- Desperdícios sinalizados por exclamações sobre os objetos; proximidade permite apresentar duas alternativas, com feedback educativo e mudança visual após o acerto.

**Correção do exemplo da torneira:** o texto anterior oferecia “tapar a torneira” ou “fechar o registro”, mas depois dizia que a escolha era “fechar a torneira”. Além de não corresponder às alternativas, fechar o registro geral também pode interromper o fluxo. A proposta passa a especificar uma torneira funcionando normalmente, aberta sem uso: **fechar a torneira pelo próprio comando** ou **deixá-la aberta enquanto ninguém usa**. A animação gira esse comando, não o registro geral da casa. Não tratar como vazamento por defeito, que exigiria outra orientação.

A intenção de ter uma alternativa “que parece certa, mas está errada” é substituída por duas ações claras no contexto descrito, sem pegadinhas ou respostas parcialmente corretas.

## 2. O que existe de fato no projeto

Inspeção estática em 26/11/2026; não foi executado Play Mode, build ou nova compilação nesta revisão documental.

| Área | Evidência encontrada | Limite do que se pode afirmar |
| --- | --- | --- |
| Versões | `ProjectSettings/ProjectVersion.txt` declara **6000.0.50f1**; diretório dessa versão existe em `~/Unity/Hub/Editor`. Consulta ao `bpy` da `.venv` retornou **5.3.0**, também fixado em `requirements.txt`. | Manter o Unity exigido. A consulta ao bpy verifica versão, não modelagem ou exportação. |
| Modelagem autoral | `Blender/gerar_casa.py` e `Blender/gerar_objetos.py` apenas imprimem mensagens de pendência. | Esqueletos; não geram geometria, UV ou FBX. Não há modelos autorais produzidos nessa pasta. |
| Montagem Unity | `Assets/Scripts/Editor/SceneBuilder.cs` registra um menu e emite um aviso. | Não monta nem salva cena. |
| Cenas e prefabs | `Assets/Scenes` e `Assets/Prefabs` contêm somente `.gitkeep`; `EditorBuildSettings.asset` tem lista de cenas vazia. | Não há cena jogável ou prefab montado nessas pastas. |
| Recursos do professor | `Assets/Models/Professor` contém 7 FBX e 20 imagens: caixa, barril, tambores, poste, pedaço de parede e texturas. | Arquivos disponíveis, sem composição de cena verificada. Não contam como três objetos autorais. Origem/licença e adequação ao requisito de modelos da Internet precisam ser conferidas. |
| Scripts do professor | `QuestaoObjetiva` oferece quatro alternativas; `QuestaoInput`, resposta numérica; `ControladorQuestao` registra respostas; `ColisaoPorta` aciona Animator por trigger; `AnimacaoR` faz rotação contínua. | São exemplos com lógica escrita, não sistemas do jogo integrados. Dependem de componentes, nomes, tags e referências; não implementam o ciclo proposto. Preservar os originais. |
| Pacotes | `Packages/manifest.json` declara apenas Visual Studio Editor 2.0.29 e toolchain Linux 2.0.11. | Não há Starter Assets identificado nos arquivos inspecionados da raiz; UI e módulos necessários não estão declarados no manifesto. Instalação/configuração e validação permanecem pendentes. |
| Compilação | `PROGRESS.md` registra sucesso anterior à organização dos recursos e, depois, bloqueio por dependências de UI/TextMeshPro, Physics, Animation e UI. | Último resultado registrado é bloqueado; não afirmar que o projeto compila hoje. |
| Jogo específico | Não foram encontrados scripts próprios de cronômetro, economômetros, menus ou desafios de consumo nos scripts da raiz. | Ainda precisam ser desenvolvidos e testados. Repositórios auxiliares não comprovam funcionamento neste projeto. |

## 3. Ciclo da partida — proposta

1. **Menu inicial:** escolher partida ou visitante. Mostrar objetivo curto: “Entre na casa e resolva quatro desperdícios de água e energia”.
2. **Entrada:** nascer no quintal cercado, diante da porta principal fechada e bloqueada por collider. Um trigger de proximidade oferece o desafio de entrada (E0 abaixo). Acertar libera a porta; abrir/fechar exige interação. Errar mantém o bloqueio e permite tentar novamente.
3. **Início da exploração:** ao atravessar pela primeira vez o trigger da entrada já liberada, ativar os quatro desperdícios e, na partida, iniciar **300 segundos**. O desafio inicial é tutorial e não consome esse tempo. Voltar ao quintal não reinicia o relógio nem os desafios.
4. **Exploração e resolução:** percorrer os quatro cômodos em qualquer ordem. Ao entrar no trigger de um desafio, mostrar a indicação “E — Interagir”; ao pressionar E, abrir pergunta com duas alternativas. Isso evita painéis se abrindo repetidamente durante a caminhada. Resolver altera o objeto, retira sua exclamação e atualiza o indicador correspondente.
5. **Encerramento:** resolver os quatro desperdícios antes do tempo acabar gera vitória. Mostrar “4/4 resolvidos”, os dois indicadores, tempo restante e uma mensagem educativa. Oferecer reiniciar, menu inicial e sair.

### Regras propostas

| Situação | Comportamento sugerido |
| --- | --- |
| Vitória | Exigir os quatro desafios internos resolvidos; apenas ficar na faixa verde não basta. A entrada é pré-requisito, não um quinto desperdício. |
| Fim do tempo | Ao chegar a zero, encerrar a partida, bloquear novas respostas e mostrar quantos desafios faltaram. Oferecer nova partida ou entrar no visitante, que começa uma visita nova. No empate temporal, aceitar o último acerto somente se registrado antes do encerramento. |
| Resposta incorreta | Não alterar objeto nem indicador; mostrar explicação específica. Sem vidas ou desconto extra: o objetivo é aprender. |
| Nova tentativa | Botão “Tentar novamente” reapresenta a mesma pergunta, sem limite. Também permitir fechar e retornar depois. Sem pontuação duplicada por acertos repetidos. |
| Leitura da pergunta | Suspender cronômetro e movimento durante pergunta/feedback. Os 5 minutos medem exploração ativa; assumir isso explicitamente na UI. Ao fechar o painel, retomar a exploração. |
| Surgimento | Quatro posições fixas, ativadas uma única vez após a entrada. Nada aleatório, sem reaparecer um desperdício já resolvido. |
| Interação após resolver | Permitir rever a explicação, sem reaplicar efeitos. Para repetir animações na apresentação, reiniciar a visita. |
| Reinício | Repor posição, porta bloqueada, perguntas, efeitos visuais, indicadores e tempo inicial; manter o modo escolhido. Restaurar também o estado de pausa e cursor. |

## 4. Economômetros — proposta didática

Representam o **controle dos desperdícios apresentados pelo jogo**, não consumo medido nem economia real. Usar o rótulo “Índice didático — 0 a 100” e explicar: **quanto maior, melhor**. Não exibir litros, kWh, dinheiro ou porcentagem de economia real.

Proposta de cálculo simples para cada recurso: **índice = 100 − 40 × quantidade de desafios ativos e não resolvidos desse recurso**, limitado entre 0 e 100. Há dois desafios de água e dois de energia. Cada situação tem o mesmo peso didático, sem sugerir equivalência de consumo entre aparelhos.

- Antes de entrar, manter as barras ocultas ou como “Aguardando início”; não sugerir uma avaliação real da casa.
- Na ativação dos desafios, cada índice passa a **20** (dois desperdícios de cada tipo).
- Um acerto soma **40 pontos** ao recurso correspondente: **20 → 60 → 100**. O outro indicador não muda.
- Erro, caminhada e passagem do tempo não mudam os índices. O cronômetro é a única pressão temporal.
- Se desafios por etapas forem aprovados futuramente, cada nova ativação reduz 40 e cada resolução devolve 40, uma única vez; essa variação não integra o mínimo proposto.

| Faixa inclusiva | Cor | Texto de apoio |
| --- | --- | --- |
| 0–24 | Vermelho | Muitos desperdícios pendentes |
| 25–49 | Laranja | Atenção aos desperdícios |
| 50–74 | Amarelo | Controle parcial |
| 75–100 | Verde | Bom controle dos desafios |

Com quatro desafios de peso fixo, a partida mínima passa por vermelho, amarelo e verde; **laranja continua definida, mas não é atingida nesse percurso**. Não acrescentar desafios só para mostrar todas as cores: demonstrar os limites na UI pelo Inspector durante teste, ou rever pesos/faixas se o autor quiser que todas apareçam jogando. Essa escolha permanece pendente. Sempre combinar cor com número e texto.

## 5. Desafios propostos

E0 é o tutorial de entrada. C1, B1, S1 e Q1 formam o mínimo: uma situação por cômodo, duas por recurso. Todas as perguntas devem explicitar o contexto da situação, e o feedback também deve aparecer após erros.

| ID / local | Situação e pergunta | Alternativa A | Alternativa B | Correta | Explicação educativa | Mudança visual/animação após acerto | Efeito no economômetro |
| --- | --- | --- | --- | --- | --- | --- | --- |
| E0 / entrada | Ao sair de um cômodo vazio, sem necessidade de manter a iluminação, qual atitude evita desperdício? | Apagar a luz. | Deixar a luz acesa até voltar. | A | Apagar uma luz desnecessária evita manter iluminação sem uso. | Cadeado/aviso de bloqueio desaparece; porta fica liberada para interação. | Nenhum; tutorial fora da contagem. |
| C1 / cozinha | A torneira funciona normalmente, mas ficou aberta e ninguém está usando a pia. O que fazer? | Deixá-la aberta enquanto ninguém usa. | Fechar a torneira pelo próprio comando. | B | Fechar a torneira quando não há uso evita que a água continue escoando sem necessidade. | Comando gira; fluxo visual e som de água cessam. | Água +40, uma vez. |
| B1 / banheiro | Durante a escovação, fora dos momentos de enxaguar, como usar a torneira? | Mantê-la fechada e abrir só quando precisar enxaguar. | Mantê-la aberta durante toda a escovação. | A | A água não precisa ficar correndo enquanto a pessoa escova os dentes. | Comando da torneira gira e o fluxo cessa; texto indica abertura apenas ao enxaguar. Não exige personagem animado. | Água +40, uma vez. |
| S1 / sala | A TV está ligada em uma sala sem ninguém assistindo. Qual ação evita esse uso desnecessário? | Deixar a TV ligada na tela de programação. | Desligar a TV pelo controle. | B | Desligar a TV quando ninguém assiste evita mantê-la em funcionamento sem uso; isso não significa consumo zero em standby. | Tela troca para material escuro; indicador de funcionamento apaga. | Energia +40, uma vez. |
| Q1 / quarto | É dia, a janela já ilumina suficientemente o quarto e a luminária está acesa sem necessidade. O que fazer? | Apagar a luminária e aproveitar a luz natural disponível. | Manter a luminária acesa mesmo sem necessidade. | A | Quando a luz natural é suficiente para a atividade, dispensar a iluminação artificial evita seu uso desnecessário. | Interruptor gira e luz/material da luminária muda para desligado; quarto continua visível. | Energia +40, uma vez. |

Não usar “fechar o registro geral”, “tampar a saída”, desligar equipamentos necessários ou presumir defeitos. Cozinha e banheiro reutilizam a mesma mecânica com contextos educativos distintos; essa repetição reduz esforço de implementação.

## 6. Menus, pausa e visitante — proposta

- **Inicial:** Iniciar partida; Visitante logo abaixo; Sair. Instrução curta de movimento, mouse, E e Esc. Navegação em primeira pessoa com Starter Assets, sem controlador próprio substituto.
- **Esc:** abrir o menu já pausa o jogo; por isso, o botão equivalente à intenção original “Pausar” deve ser **Continuar** quando já pausado. Incluir Reiniciar, Menu inicial e Sair. Fechar pelo Esc retoma o estado anterior.
- **Perguntas:** um painel Unity UI compartilhado com enunciado, duas alternativas, feedback, tentar novamente e fechar. Desabilitar movimento/olhar enquanto o cursor estiver livre. Esc sobre pergunta abre pausa; continuar retorna à pergunta, sem deixar o cronômetro correr atrás dela.
- **Pausa:** congelar relógio, movimentos, animações de jogo e efeitos/sons associados; botões continuam utilizáveis. Centralizar o controle para pergunta e menu não disputarem a retomada.
- **Visitante:** mesma casa, bloqueio inicial, perguntas, portas, animações, exclamações e economômetros, mas sem cronômetro nem derrota. Assim permite demonstrar inclusive o acesso bloqueado e sua liberação. Ao resolver tudo, mostrar conclusão discreta e permitir continuar caminhando.
- **Reiniciar visita:** repõe também o bloqueio da entrada e todos os efeitos, permitindo repetir a demonstração. Usar os mesmos scripts da partida com uma opção de modo, sem duplicar a casa.
- **Sair:** fecha o executável; o fechamento deve ser validado em build, não inferido apenas do Editor. Voltar ao menu inicial é uma ação separada.

## 7. Casa, modelos e apresentação visual — proposta

**Casa autoral:** gerar em Blender com Python/bpy uma planta compacta, sala ligada à cozinha, pequeno acesso ao quarto e banheiro. Criar paredes segmentadas com vãos reais, sem depender de paredes invisíveis. Dimensões e corredores devem ser testados com a cápsula do Starter Assets.

**Três objetos autorais adicionais, além da casa:**

| Objeto | Construção simples no Blender | Utilidade |
| --- | --- | --- |
| Torneira | Cilindros com poucos lados, bica simples e comando separado com pivô próprio. | Duplicar nas duas pias; girar o comando e posicionar fluxo de água. Duas instâncias contam como um modelo autoral, não dois. |
| Televisão | Caixa fina, moldura, tela separada e pés simples. | Desafio da sala; material da tela ligado/desligado. |
| Luminária de mesa | Base, haste e cúpula de poucos lados, com interruptor separado. | Desafio do quarto; rotação do interruptor e luz ligada/desligada. |

Salvar os `.blend` e exportar **casa e todos os modelos em FBX**, preservando peças móveis separadas e pivôs. Automatizar geometria, UV e exportação com bpy; verificar escala, orientação, materiais e importação no Unity. Não contar objetos do professor como autoria própria.

**Modelos externos:** buscar poucos móveis prontos, preferencialmente sofá e cama, mais pia/vaso sanitário se necessário. Registrar URL, autor e licença dos arquivos efetivamente escolhidos; verificar compatibilidade visual e evitar pacotes grandes com scripts. Os recursos do professor podem ser avaliados como apoio, mas não substituem a comprovação de modelos obtidos na Internet. Nenhum download ou licença foi validado nesta revisão.

**Papel de parede e UV:** aplicar uma textura discreta repetível nas paredes dos quatro cômodos, mantendo o estilo ultra low-poly. Fazer UV explícito nas paredes e nos três objetos; conferir escala do padrão em paredes de tamanhos diferentes, cantos e entorno de portas/janelas. Cores sólidas não demonstram sozinhas mapeamento adequado: usar padrões visíveis em superfícies selecionadas e uma textura quadriculada temporária para inspeção no Blender.

**Portas e janelas:** pelo menos duas portas modeladas (principal e banheiro), com folhas separadas e pivô na dobradiça; ambas abrem e fecham por interação. A principal só responde após E0. Criar janelas com vãos e molduras; janela do quarto sustenta o contexto da luz natural. Janelas fixas bastam. Manter colliders sólidos nas folhas e paredes; triggers de interação são volumes separados. Evitar fechar uma porta sobre o jogador.

**Terreno cercado:** uma única cena jogável com pequeno **Unity Terrain**, casa e quintal delimitados por muros baixos com colliders. Impedir fuga por saltos ou frestas nos testes; evitar cenário extenso. Menu como Canvas da mesma cena reduz trabalho e mantém todo o ambiente 3D em um terreno cercado. Garantir colliders também no piso e nos objetos que bloqueiam passagem.

**Automação UnityEditor:** futuramente, o SceneBuilder deve posicionar os FBX, terreno, muros, colliders, Starter Assets, triggers e Canvas, ligar referências e salvar a cena. Manter scripts C# pequenos, com responsabilidades claras: partida/pausa, desafios/UI e portas/animações. São responsabilidades propostas, não arquivos existentes nem uma arquitetura aprovada. Não criar frameworks, sistemas de inventário ou dependências desnecessárias.

## 8. Dois candidatos a recursos adicionais do Unity

**Sugestões condicionais:** o enunciado exige dois recursos não abordados em aula. Não há evidência suficiente sobre o conteúdo das aulas; confirmar com o professor **antes de contar estes recursos para o item 7**. Se já foram ensinados, escolher substitutos com ele. Dois usos de um mesmo recurso não contam automaticamente como dois recursos novos.

| Candidato | Uso relacionado ao tema e baixo esforço | Demonstração proposta | Pendência |
| --- | --- | --- | --- |
| Particle System | Pequeno fluxo de partículas azuis na torneira, reutilizado no banheiro, encerrado após acerto. Sem simulação física de fluidos. | Mostrar o componente e o fluxo antes/depois de fechar a torneira. | Confirmar novidade nas aulas, módulo necessário, material e comportamento na pausa. |
| Áudio espacial com AudioSource 3D | Som curto de água em loop junto à pia, cuja intensidade percebida varia com a distância; parar ao resolver. Ajuda a localizar desperdícios. | Aproximar/afastar o jogador e depois resolver; mostrar configuração espacial. | Confirmar que áudio 3D é aceito como recurso novo distinto; selecionar som com licença adequada e validar pausa. |

Referências técnicas consultadas para Unity 6.0: [Particle System](https://docs.unity3d.com/6000.0/Documentation/Manual/PartSysUsage.html) e [AudioSource](https://docs.unity3d.com/6000.0/Documentation/Manual/class-AudioSource.html). São candidatos compatíveis com a proposta, não recursos já instalados ou testados. A referência de [carregamento de cena](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SceneManagement.SceneManager.LoadScene.html) orienta uma possível implementação simples do reinício, que ainda precisa restaurar todo o estado da partida.

## 9. Cobertura dos 13 critérios do ANEXO I

Os resumos abaixo não substituem o texto oficial de `docs/enunciado_do_trabalho.md`. **Todas as demonstrações são planejadas, ainda não verificadas.** Na entrega, preencher a tabela oficial somente com “Completo” ou “Não realizado”, conforme evidência; não pré-marcar estes itens a partir de propostas.

| Item | Critério resumido | Proposta que o atende | Como demonstrar |
| --- | --- | --- | --- |
| 1 | Tema educacional e objetivos | Uso consciente de água e energia; escolhas contextualizadas e feedback. | Explicar objetivo e distinguir índice didático de consumo real. |
| 2 | Casa construída no Blender | Casa autoral de quatro cômodos. | Abrir `.blend`, mostrar planta, cômodos, portas e janelas. |
| 3 | Papel de parede mapeado | Textura nas paredes dos cômodos. | Mostrar UV e textura aplicada, incluindo cantos e aberturas. |
| 4 | Três objetos adicionais autorais | Torneira, TV e luminária. | Mostrar os três modelos no Blender e peças móveis separadas. |
| 5 | Mapeamento adequado nos modelos | UV da casa e objetos; padrão com escala consistente. | Inspecionar UV e textura quadriculada/padrão sem esticamento ou desalinhamento. |
| 6 | Cena Unity, modelos importados/baixados e terreno cercado | FBX autorais, móveis externos, Terrain e muros. | No Editor, identificar origens, composição, colliders e limites do terreno; navegar com Starter Assets. |
| 7 | Pelo menos dois recursos novos | Partículas e áudio 3D, condicionados à confirmação do professor. | Mostrar componentes e efeito em jogo, identificando quais foram confirmados como não vistos em aula. |
| 8 | Scripts e funcionamento de menus | Menu inicial, pausa, reinício, retorno e saída. | Mostrar C#, botões/textos no Canvas e funcionamento em jogo; validar saída no executável. |
| 9 | Cena realizando objetivos educacionais | Quatro desperdícios com explicações e correções visuais. | Resolver exemplos de água e energia, mostrar índices e conclusão; visitante para apresentação sem pressa. |
| 10 | Script de restrição de acesso com desafio | E0, trigger, estado de liberação e collider da porta. | Mostrar script e referências; tentar atravessar bloqueado, responder e entrar. |
| 11 | Script de abrir/fechar portas | Porta principal liberada e porta do banheiro. | Mostrar script, pivôs e triggers; abrir e fechar em jogo. |
| 12 | Script de animação por transformação geométrica | Rotação do comando da torneira ao acertar. | Mostrar trecho C# responsável pela rotação e executar a animação; não depender apenas de apagar um objeto. |
| 13 | Scripts de controle da interface Unity UI | Pergunta com duas alternativas, feedback, barras, contador e modo visitante. | Mostrar script/referências do Canvas, responder errado/certo e observar atualização sem duplicação. |

## 10. Prioridades e prazo — proposta de execução

Entrega: **03/12/2026 às 12h (America/Sao_Paulo)**, com link para download do projeto Unity e tabela do ANEXO I preenchida no Moodle. Apresentação individual de **15 minutos**, nas datas previstas de 26/11 e 03/12; confirmar qual é a data do autor. O planejamento abaixo pressupõe apresentação em 03/12 e deve ser revisto se necessário.

### Escopo mínimo para entrega

1. **26–27/11:** confirmar regras e os dois recursos novos; resolver dependências registradas e validar compilação em **6000.0.50f1**. Configurar Starter Assets e Unity UI. Fazer uma interação simples funcionar antes de multiplicá-la.
2. **27–29/11:** produzir casa, três objetos, UV/papel de parede e FBX via bpy; selecionar móveis externos com origem registrada; montar cena única com UnityEditor, terreno cercado, colisores, duas portas e bloqueio inicial.
3. **29/11–01/12:** concluir os quatro desafios fixos, animação geométrica, indicadores, cronômetro, menus e visitante. Integrar e verificar os dois recursos confirmados. Compilar após cada etapa de código.
4. **02/12:** testar no Editor e em build; ensaiar os 13 critérios, conferir modelos/UV e preparar entrega. Corrigir falhas antes de acrescentar conteúdo.
5. **03/12, antes das 12h:** reservar a manhã para verificar o pacote/link acessível e enviar projeto e tabela; evitar depender de nova implementação nessa janela.

O mínimo inclui os requisitos acadêmicos, não apenas um protótipo navegável. Se faltar tempo, retirar extras; não reclassificar requisito obrigatório como opcional nem alegar cobertura sem demonstrar.

### Melhorias opcionais, somente após validar o mínimo

- Surgimento por etapas, variação da ordem ou outras perguntas.
- Desafio de geladeira aberta e animação de sua porta (exige novo modelo/contexto e reequilíbrio dos índices).
- Ajuste de dificuldade/tempo, transições suaves das barras e acabamento de áudio.
- Decoração adicional e resumo dos hábitos aprendidos.

Fora do escopo recomendado: outras casas/cenas jogáveis, personagens/IA, inventário, ranking, contas, salvamento, economia real calculada ou simulação de fluidos.

### Roteiro de apresentação de 15 minutos

| Tempo | Demonstração |
| --- | --- |
| 0–1 min | Tema e finalidade, item 1. |
| 1–4 min | Blender: casa, papel de parede, três objetos e UV, itens 2–5. |
| 4–6 min | Unity Editor: modelos, terreno e dois recursos novos confirmados, itens 6–7. |
| 6–8 min | Scripts/Canvas dos menus e UI, itens 8 e 13; mostrar partida e pausa brevemente. |
| 8–12 min | Visitante: bloqueio, erro/acerto, entrada, portas, desperdícios e animação; relacionar scripts aos itens 9–12 e atualização da UI ao 13. |
| 12–14 min | Conclusão, reinício, evidência do fim do tempo e saída em build. Para demonstrar timeout rapidamente, usar duração curta no Inspector apenas no ensaio/demonstração e restaurar 300 segundos na entrega. |
| 14–15 min | Margem e declaração explícita dos itens não desenvolvidos, conforme o enunciado. |

Deixar Blender, cena e scripts relevantes preparados antes de apresentar. Visitante facilita a demonstração, mas não substitui o teste real da partida cronometrada.

### Verificações futuras necessárias

- Compilação sem erros; importação FBX e montagem de cena verificadas, sem alterar terceiros desnecessariamente.
- Impedir passagem pela entrada antes de E0, inclusive por janelas/muros; depois permitir abrir e fechar as duas portas.
- Testar erro, nova tentativa, acerto único, reabertura do feedback e resolução em ordens diferentes.
- Conferir 20 → 60 → 100 por recurso, limites das quatro cores e ausência de pontuação duplicada.
- Testar pausa sobre pergunta, retomada, timeout, vitória, reinício e troca de modos, sem cursor ou tempo presos.
- Verificar visitante sem relógio, com todas as interações e reinício reproduzível.
- Inspecionar UV, autoria, licenças, colliders, legibilidade e áudio/partículas; demonstrar os 13 critérios e testar o pacote de entrega.

## 11. Divergências documentais e decisões pendentes

| Divergência ou dúvida | Encaminhamento proposto, sem alterar os outros documentos nesta etapa |
| --- | --- |
| `tema_do_trabalho.md` cita sala, cozinha e quarto; as ideias incluem banheiro. | Manter quatro cômodos, conforme pedido atual. Harmonizar o tema posteriormente. |
| Exemplo original da torneira troca a alternativa correta e confunde torneira/registro. | Correção aplicada neste documento: contexto sem defeito e comando da própria torneira. |
| Ideia de alternativa enganosa versus finalidade educativa. | Usar as duas ações inequívocas da tabela; validar os textos com o autor. |
| Menu dizia “pausar” após apertar Esc. | Proposta: Esc já pausa e botão passa a “Continuar”; manter reiniciar/sair. |
| Quatro cores versus poucos desafios fixos. | Faixas definidas, mas laranja não aparece naturalmente com os pesos sugeridos; decidir se isso é aceitável. |
| `docs/Tema.txt` e checklist inicial do `PROGRESS.md` ainda tratam tema/escopo como pendentes, embora `tema_do_trabalho.md` descreva o tema. | Tema está redigido; aprovação/publicação no Moodle e escopo final não foram verificados. Não marcar esses passos como concluídos. |
| `README.md` menciona `docs/Requisitos.pdf` provisório e importação não validada; há enunciado transcrito e validações posteriores no progresso. | README está desatualizado nesses pontos. Usar enunciado atual e separar sucesso anterior de compilação do bloqueio posterior. |
| `ideias_arquitetura.md` pede modularização e “sem comentários, apenas docstrings”. | Evitar modularização excessiva; Python aceita docstrings, C# usa outra convenção de documentação. Definir a convenção antes de implementar, sem mexer nos exemplos do professor. |
| `QuestaoObjetiva` usa quatro alternativas e pausas próprias; proposta usa duas e controle central de pausa. | Criar scripts próprios simples ou adaptação separada, preservando terceiros; ainda não implementado. |
| `ColisaoPorta` abre por trigger/Animator, mas não verifica E0; `AnimacaoR` gira continuamente. | Não confundir exemplos com bloqueio educativo ou animação acionada por acerto. Criar integração própria e demonstrá-la. |
| README menciona projeto auxiliar Unity-MCP em outra versão. | A referência desta entrega é a raiz em 6000.0.50f1; não migrar para a versão auxiliar. |

**Decisões a tomar:** aprovar os quatro desafios e três objetos; aceitar início do relógio após entrada e suspensão durante perguntas; confirmar pesos/faixas (incluindo laranja), tentativas sem penalidade e visitante com bloqueio inicial; escolher modelos externos e textura; confirmar com o professor os dois recursos novos e a data de apresentação. Até essa confirmação, os detalhes novos continuam sendo sugestões.
