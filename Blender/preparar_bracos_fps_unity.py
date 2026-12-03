import bpy
from mathutils import Vector
from pathlib import Path


RAIZ = Path(__file__).resolve().parents[1]
ORIGEM = RAIZ / "Assets" / "Models" / "Externos" / "BracosFPS_JToastie.glb"
DESTINO = RAIZ / "Assets" / "Models" / "Externos" / "BracosFPS_Limpo.fbx"
ESCALA = 0.06


bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete(use_global=False)
bpy.ops.import_scene.gltf(filepath=str(ORIGEM))

origem = next(objeto for objeto in bpy.context.scene.objects if objeto.type == "MESH" and objeto.name == "ArmModel")
avaliado = origem.evaluated_get(bpy.context.evaluated_depsgraph_get())
malha = bpy.data.meshes.new_from_object(avaliado)
bracos = bpy.data.objects.new("BracosFPS_Limpo", malha)
bpy.context.collection.objects.link(bracos)

coordenadas_mundo = [origem.matrix_world @ vertice.co for vertice in malha.vertices]
minimo_x = min(coordenada.x for coordenada in coordenadas_mundo)
for vertice, coordenada in zip(malha.vertices, coordenadas_mundo):
    vertice.co = Vector((
        coordenada.y * ESCALA,
        coordenada.z * ESCALA,
        (coordenada.x - minimo_x) * ESCALA,
    ))

for objeto in list(bpy.context.scene.objects):
    if objeto != bracos:
        bpy.data.objects.remove(objeto, do_unlink=True)

bpy.context.view_layer.objects.active = bracos
bracos.select_set(True)
bpy.ops.export_scene.fbx(
    filepath=str(DESTINO),
    use_selection=True,
    object_types={"MESH"},
    axis_forward="-Z",
    axis_up="Y",
    apply_unit_scale=True,
    apply_scale_options="FBX_SCALE_UNITS",
    use_triangles=True,
    add_leaf_bones=False,
    bake_anim=False,
    path_mode="RELATIVE",
)
