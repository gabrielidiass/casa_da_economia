# Casa da Economia

Estrutura inicial para um projeto de computação gráfica com Blender e Unity.

```text
AGENTS.md
README.md
PROGRESS.md
docs/
  Requisitos.pdf
  Tema.txt
Blender/
  gerar_casa.py
  gerar_objetos.py
Assets/
  Models/
  Textures/
  Scenes/
  Prefabs/
  Scripts/
    Editor/
      SceneBuilder.cs
ProjectSettings/
Packages/
```

## Estado inicial

Os geradores e o SceneBuilder são esqueletos, ainda sem geração de conteúdo.
`docs/Requisitos.pdf` é um aviso provisório: substitua pelo documento original.
Complete `docs/Tema.txt` com o tema e o escopo aprovados.

Python 3.13 e bpy 5.3.0 estão disponíveis em `.venv`:

```bash
source .venv/bin/activate
python Blender/gerar_casa.py
python Blender/gerar_objetos.py
```

A raiz foi preparada para Unity 6000.0.50f1, versão instalada localmente.
As demais configurações serão geradas pelo Unity ao abrir a pasta como projeto.
A importação e execução no Editor ainda não foram validadas.

Os repositórios auxiliares `Unity-MCP/` e `dcc-mcp-blender/` foram preservados.
O projeto separado `Unity-MCP/` declara Unity 6000.6.2f1.
