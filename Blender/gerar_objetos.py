"""Gera ObjetosEconomia.blend e os FBX individuais com Blender em segundo plano."""

import sys
from math import radians
from pathlib import Path

import bpy
from mathutils import Euler, Vector

PASTA = Path(__file__).resolve().parent
sys.path.insert(0, str(PASTA))
from cozinha_banho import cozinha
from sala_quarto import quarto, sala


def exportar(nome, partes, destino):
    corpo = partes[0]
    apoio_z = min((obj.matrix_world @ v.co).z for obj in partes for v in obj.data.vertices)
    origem = Vector((corpo.matrix_world.translation.x, corpo.matrix_world.translation.y, apoio_z))
    raiz = bpy.data.objects.new(nome, None)
    raiz.empty_display_size = 0.07
    bpy.context.collection.objects.link(raiz)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in partes:
        matriz = obj.matrix_world.copy()
        matriz.translation -= origem
        obj.parent = raiz
        obj.matrix_world = matriz
        obj.select_set(True)
    raiz.select_set(True)
    bpy.context.view_layer.objects.active = raiz
    bpy.ops.export_scene.fbx(filepath=str(destino / (nome + ".fbx")), use_selection=True,
                             object_types={"EMPTY", "MESH"}, apply_scale_options="FBX_SCALE_UNITS",
                             axis_forward="-Z", axis_up="Y", bake_anim=False, add_leaf_bones=False)
    return raiz


def main():
    if not bpy.app.background:
        raise RuntimeError("Execute pelo terminal com blender --background --python Blender/gerar_objetos.py")
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.scene.unit_settings.system = "METRIC"
    cozinha()
    sala()
    quarto()
    bpy.context.view_layer.update()
    grupos = {
        "Torneira": ["Torneira_Cozinha", "Comando_Torneira_Cozinha"],
        "TV": ["Sala_TV", "Sala_TV_ImagemLigada"],
        "Luminaria": ["Quarto_Luminaria", "Quarto_Luminaria_Cupula", "Quarto_Luminaria_Interruptor"],
    }
    destino = PASTA.parent / "Assets" / "Models" / "ObjetosCasa"
    destino.mkdir(parents=True, exist_ok=True)
    raizes = []
    for nome, nomes_partes in grupos.items():
        partes = [bpy.data.objects[n] for n in nomes_partes]
        raizes.append(exportar(nome, partes, destino))

    manter = {obj for raiz in raizes for obj in [raiz, *raiz.children]}
    for obj in list(bpy.data.objects):
        if obj not in manter:
            bpy.data.objects.remove(obj, do_unlink=True)
    for x, raiz in zip((-1.30, 0, 1.46), raizes):
        raiz.location.x = x
    bpy.ops.object.select_all(action="DESELECT")
    for area in bpy.context.screen.areas:
        if area.type == "VIEW_3D":
            vista = area.spaces.active
            vista.shading.color_type = "MATERIAL"
            vista.overlay.show_overlays = False
            vista.region_3d.view_rotation = Euler((radians(73), 0, radians(8))).to_quaternion()
            vista.region_3d.view_distance = 4.35
            vista.region_3d.view_location = (0.1, 0, 0.45)
            vista.region_3d.view_perspective = "ORTHO"
    bpy.data.orphans_purge(do_recursive=True)
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.wm.save_as_mainfile(filepath=str(PASTA / "ObjetosEconomia.blend"))


if __name__ == "__main__":
    main()
