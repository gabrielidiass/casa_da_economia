import bpy
import os
import sys


def argumento(nome):
    argumentos = sys.argv[sys.argv.index("--") + 1:]
    return argumentos[argumentos.index(nome) + 1]


origem = argumento("--origem")
destino = argumento("--destino")

bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=origem)

for objeto in bpy.context.scene.objects:
    objeto.select_set(True)

os.makedirs(os.path.dirname(destino), exist_ok=True)
bpy.ops.export_scene.fbx(
    filepath=destino,
    use_selection=False,
    add_leaf_bones=False,
    bake_anim=False,
    apply_scale_options="FBX_SCALE_UNITS",
    path_mode="COPY",
)
