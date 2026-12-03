"""Reabre a casa em segundo plano e gera duas vistas de apresentação em docs/imagens."""

import math
from pathlib import Path

import bpy
from mathutils import Vector


PROJETO = Path(__file__).resolve().parents[1]


def apontar(objeto, alvo):
    objeto.rotation_euler = (Vector(alvo) - objeto.location).to_track_quat("-Z", "Y").to_euler()


def estudio(cena):
    cena.render.engine = "CYCLES"
    cena.cycles.device = "CPU"
    cena.cycles.samples = 12
    cena.cycles.use_denoising = True
    cena.render.threads_mode = "FIXED"
    cena.render.threads = 4
    cena.render.resolution_percentage = 100
    cena.render.image_settings.file_format = "JPEG"
    cena.render.image_settings.quality = 93
    cena.render.film_transparent = False
    cena.view_settings.view_transform = "AgX"
    cena.view_settings.exposure = 0.15
    cena.world = bpy.data.worlds.new("CeuDoEstudio")
    cena.world.use_nodes = True
    fundo = cena.world.node_tree.nodes.get("Background")
    fundo.inputs["Color"].default_value = (0.82, 0.88, 1.0, 1)
    fundo.inputs["Strength"].default_value = 0.48

    bpy.ops.mesh.primitive_plane_add(size=200, location=(0, 0, -0.24))
    terreno = bpy.context.object
    terreno.name = "PlanoDoEstudio"
    solo = bpy.data.materials.new("SoloDoEstudio")
    solo.use_nodes = True
    shader = solo.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (0.46, 0.42, 0.33, 1)
    shader.inputs["Roughness"].default_value = 1
    terreno.data.materials.append(solo)

    bpy.ops.object.light_add(type="SUN", location=(-11, -15, 18))
    sol = bpy.context.object
    apontar(sol, (0, 0, 0))
    sol.data.energy = 2.6
    sol.data.color = (1, 0.92, 0.81)
    sol.data.angle = math.radians(12)
    bpy.ops.object.camera_add()
    cena.camera = bpy.context.object
    cena.camera.data.type = "ORTHO"


def fotografar(cena, nome, alvo, direcao, largura, resolucao):
    cena.camera.location = Vector(alvo) + Vector(direcao)
    apontar(cena.camera, alvo)
    cena.camera.data.ortho_scale = largura
    cena.render.resolution_x, cena.render.resolution_y = resolucao
    destino = PROJETO / "docs" / "imagens" / nome
    destino.parent.mkdir(parents=True, exist_ok=True)
    cena.render.filepath = str(destino)
    bpy.ops.render.render(write_still=True)


def main():
    if not bpy.app.background:
        raise RuntimeError("Execute em outro processo com blender --background --python Blender/renderizar_casa.py")
    arquivo = PROJETO / "Blender" / "CasaEconomia.blend"
    bpy.ops.wm.open_mainfile(filepath=str(arquivo))
    cena = bpy.context.scene
    teto = cena.objects["Teto"]
    partes_teto = [teto, *teto.children_recursive]
    for objeto in partes_teto:
        objeto.hide_render = False
        objeto.hide_viewport = False
    estudio(cena)
    fotografar(cena, "casa_exterior.jpg", (0, 0, 1.7), (-42, -80, 42), 60, (1280, 700))
    for objeto in partes_teto:
        objeto.hide_render = True
    fotografar(cena, "casa_planta.jpg", (0, 0, 1.22), (-2, -9, 35), 20.2, (1200, 1200))


if __name__ == "__main__":
    main()
