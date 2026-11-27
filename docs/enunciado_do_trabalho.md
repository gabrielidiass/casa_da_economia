<!-- Transcrição integral de enunciado_do_trabalho.pdf (3 páginas). Grafia original preservada; formatação adaptada para Markdown. -->

INSTITUTO FEDERAL DE
EDUCAÇÃO, CIÊNCIA E TECNOLOGIA
SUL-RIO-GRANDENSE
Campus Passo Fundo

# Trabalho II

Curso: Ciência da Computação

Disciplina: Computação Gráfica

## Enunciado

Desenvolva um ambiente 3D interativo com foco educacional, seguindo as orientações abaixo:

## 1. Tema do Trabalho
A versão Unity 6, versão 6000.0.50f1 é obrigatória, não pode ser outra

O tema do trabalho deverá ser definido até o final da aula do dia 12 de novembro de 2026 e publicado no fórum disponibilizado no Moodle, dentro do prazo estabelecido.

O tema deve estar relacionado ao ensino e à aprendizagem, utilizando recursos de um ambiente virtual 3D para apresentar conteúdos didáticos de forma interativa. Alguns exemplos incluem:

a) a) Uma aplicação 3D para auxiliar no ensino da tabuada ou de outros conteúdos de matemática, na qual o usuário enfrenta desafios no ambiente virtual. Para abrir portas ou desbloquear recursos, deverá resolver operações ou equações matemáticas.

b) b) Um jogo de coleta de objetos que representem vogais, figuras geométricas, cores ou outros elementos didáticos, com o objetivo de auxiliar no processo de aprendizagem.

Outras propostas também são permitidas, desde que estejam relacionadas ao ensino e apresentem uma finalidade didática.

## 2. Modelagem no Blender

O Construa modelos 3D no Blender, atendendo aos seguintes requisitos:

a) Crie uma casa, contendo três ou mais cômodos, com sala, cozinha, entre outros.

b) Aplique textura de papel de parede e insira objetos condizentes com cada cômodo (por exemplo, sofá na sala, geladeira na cozinha etc.).

c) Modele as aberturas de portas e janelas. Deve conter, pelo menos, duas portas.

d) Modele pelo menos 3 objetos adicionais para compor a cena 3D.

e) Exporte todos os modelos no formato FBX.

f) Realize o mapeamento adequado de texturas, evitando esticamentos ou desalinhamentos. Texturas gratuitas podem ser encontradas em: https://www.textures.com/

## 3. Desenvolvimento no Unity

Implemente uma cena utilizando o motor gráfico Unity, conforme os critérios abaixo:

a) Importe os modelos criados no Blender para o Unity.

b) Adicione modelos 3D prontos disponíveis na Internet. Exemplo: https://free3d.com/pt/3d-models/fbx

c) Cada cena deve conter um terreno cercado (por muros, montanhas etc.) que delimite a área de navegação.

d) Implemente navegação em primeira pessoa utilizando o pacote Starter Assets - Character Controller.

e) Configure colisores (colliders) para as paredes, muros e objetos.

f) Adicione pelo menos dois recursos adicionais do Unity que não foram abordados em aula, como: água, partículas, inteligência artificial (IA), personagens, efeitos visuais, entre outros disponíveis na Unity Asset Store.

g) Desenvolva uma interface 2D (UI) com Unity UI, incluindo scripts C# para controlar a interação do usuário com os elementos da interface.

h) Crie um menu inicial para começar a aplicação e um menu de pausa/saída para encerrar o programa ou retornar à aplicação.

## 4. Interações e Scripts

Implemente scripts em C# para tornar a aplicação interativa, sendo que os mesmos devem estar relacionados ao tema educacional escolhido para o trabalho. Use eventos de colisão (trigger) para acionar eventos na cena:

a) Script para restringir o acesso a uma casa na cena, liberando o acesso apenas após a resolução de um desafio.

b) Script para abrir e fechar portas com base na interação do jogador.

c) Script para acionar uma animação na cena envolvendo transformações geométricas (rotação, escala e/ou translação).

## Orientações para a apresentação e entrega do trabalho

I. Trabalho individual.

II. Apresentação do trabalho:

a. A apresentação deve contemplar todas as etapas desenvolvidas no trabalho e seguir os critérios definidos no ANEXO I.

b. A apresentação do trabalho é obrigatória e deverá ocorrer nas aulas dos dias 26 de novembro e 3 de dezembro de 2026.

c. Cada estudante terá 15 minutos para realizar a apresentação do trabalho.

III. Entregar o link para download do projeto Unity desenvolvido no Moodle até às 12h:00min do dia 3 de dezembro de 2026.

IV. Entregar no Moodle a tabela do ANEXO I preenchida até às 12h:00min do dia 3 de dezembro de 2026.

V. Peso do trabalho: 3 pontos.

## ANEXO I - CRITÉRIOS DA APRESENTAÇÃO DO TRABALHO

A apresentação do trabalho deve contemplar os itens listados na tabela a seguir. Não é necessário seguir a ordem exata dos itens, mas indique claramente qual item está sendo apresentado no momento, para facilitar a organização e compreensão.

Ao final da apresentação, o estudante deve mencionar explicitamente quais itens não foram desenvolvidos.

Além disso, é necessário entregar no Moodle uma cópia da tabela abaixo com a coluna “Desenvolvimento” preenchida com uma das seguintes opções:

- Completo
- Não realizado

| Item | Apresentação | Desenvolvimento |
| --- | --- | --- |
| 1 | Apresentação do tema educacional escolhido e seus objetivos. | |
| 2 | Blender – Apresentação da casa construída. | |
| 3 | Blender – Apresentação do mapeamento de textura (papel de parede) nos cômodos de uma das casas. | |
| 4 | Blender – Apresentação dos três objetos adicionais construídos. | |
| 5 | Blender – Demonstração do mapeamento adequado das texturas nos modelos 3D criados. | |
| 6 | Unity (Editor) – Apresentação da cena criada: mostrar os modelos 3D importados/baixados, bem como a composição do terreno cercado por muros ou montanhas. | |
| 7 | Unity (Editor) – Apresentação de pelo menos dois recursos novos do Unity implementados no projeto. | |
| 8 | Unity/VSCode – Apresentar os scripts dos menus (início, pausa/saída), os elementos de interface (botões, textos etc.)<br>Modo Jogo – Mostrar os menus em funcionamento. | |
| 9 | Modo Jogo – Demonstração da cena, com foco na realização dos objetivos educacionais. | |
| 10 | Unity/VSCode – Apresentar o script que restringe o acesso a uma das casas na cena, explicando os elementos envolvidos (triggers, objetos etc).<br>Modo Jogo – Mostrar o jogador sendo bloqueado e, posteriormente, tendo acesso após cumprir o desafio. | |
| 11 | Unity/VSCode – Apresentar o script para abertura/fechamento de portas e os elementos envolvidos.<br>Modo Jogo – Demonstrar o funcionamento dessa mecânica no ambiente 3D. | |
| 12 | Unity/VSCode – Apresentar o script de animação com transformação geométrica (rotação, escala e/ou translação).<br>Modo Jogo – Mostrar a animação em funcionamento. | |
| 13 | Unity/VSCode – Apresentar os scripts de controle da interface 2D (Unity UI) com base na interação do usuário.<br>Modo Jogo – Demonstrar o funcionamento da interface 2D. | |
