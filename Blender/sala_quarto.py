"""Monta o mobiliário low-poly da sala e do quarto em metros, com o fundo em Y=0."""

from math import radians

import bpy


CORES = {
    "Nogueira": "805339", "Carvalho": "BF8B62", "Palha": "EBCDA4",
    "Argila": "B96547", "Paprica": "DB8563", "Linho": "F1E2C5",
    "Eucalipto": "558576", "Musgo": "315D55", "Salvia": "94B29A",
    "Mostarda": "E1AF59", "Grafite": "303C41", "Tela": "508E99",
    "Petroleo": "24575F", "Dourado": "DEAF6B",
}


def _material(nome):
    chave = "Mobilia_" + nome
    material = bpy.data.materials.get(chave)
    if material is None:
        rgb = bytes.fromhex(CORES[nome])
        cor = tuple(((v / 255 + 0.055) / 1.055) ** 2.4 for v in rgb) + (1.0,)
        material = bpy.data.materials.new(chave)
        material.diffuse_color = cor
        material.use_nodes = True
        shader = material.node_tree.nodes.get("Principled BSDF")
        shader.inputs["Base Color"].default_value = cor
        shader.inputs["Roughness"].default_value = 0.7
    return material


def _bloco(posicao, dimensoes, cor, chanfro=0, angulos=(0, 0, 0)):
    bpy.ops.mesh.primitive_cube_add(size=1, location=posicao)
    obj = bpy.context.object
    obj.dimensions = dimensoes
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if chanfro:
        mod = obj.modifiers.new("Cantos", "BEVEL")
        mod.width = chanfro
        mod.segments = 1
        bpy.ops.object.modifier_apply(modifier=mod.name)
    obj.rotation_euler = tuple(radians(a) for a in angulos)
    obj.data.materials.append(_material(cor))
    return obj


def _tronco(posicao, base, topo, altura, cor, lados=12):
    bpy.ops.mesh.primitive_cone_add(vertices=lados, radius1=base, radius2=topo,
                                    depth=altura, location=posicao)
    obj = bpy.context.object
    obj.data.materials.append(_material(cor))
    return obj


def _juntar(nome, partes):
    bpy.ops.object.select_all(action="DESELECT")
    for parte in partes:
        parte.select_set(True)
    obj = partes[0]
    bpy.context.view_layer.objects.active = obj
    if len(partes) > 1:
        bpy.ops.object.join()
    obj.name = nome
    obj.data.name = nome
    return obj


def _sofa():
    partes = [
        _bloco((2.5, -3.16, 0.27), (2.54, 0.91, 0.27), "Musgo", 0.055),
        _bloco((2.5, -3.49, 0.68), (2.38, 0.22, 0.64), "Eucalipto", 0.07, (7, 0, 0)),
    ]
    for x in (1.39, 3.61):
        partes.append(_bloco((x, -3.14, 0.53), (0.25, 0.93, 0.42), "Eucalipto", 0.067))
        for y in (-2.84, -3.43):
            partes.append(_tronco((x, y, 0.09), 0.047, 0.065, 0.18, "Nogueira", 8))
    for x in (1.99, 3.01):
        partes.append(_bloco((x, -3.06, 0.48), (1.01, 0.70, 0.2), "Salvia", 0.056))
    partes.append(_bloco((3.27, -3.28, 0.75), (0.42, 0.17, 0.39), "Mostarda", 0.055, (12, -9, 0)))
    return _juntar("Sala_Sofa", partes)


def _rack():
    partes = [
        _bloco((2.5, -0.35, 0.59), (2.34, 0.53, 0.09), "Carvalho", 0.017),
        _bloco((2.5, -0.35, 0.22), (2.26, 0.50, 0.08), "Carvalho", 0.015),
        _bloco((2.5, -0.13, 0.40), (2.22, 0.05, 0.35), "Nogueira"),
    ]
    for x in (1.43, 2.48, 3.57):
        partes.append(_bloco((x, -0.35, 0.40), (0.055, 0.49, 0.31), "Carvalho"))
    partes.append(_bloco((3.04, -0.59, 0.40), (0.99, 0.045, 0.282), "Palha", 0.008))
    partes.append(_bloco((3.04, -0.62, 0.48), (0.17, 0.025, 0.025), "Nogueira", 0.005))
    for x in (1.5, 3.5):
        for y in (-0.52, -0.17):
            partes.append(_tronco((x, y, 0.09), 0.035, 0.055, 0.18, "Nogueira", 8))
    for x, cor, angulo in ((1.67, "Eucalipto", 0), (1.76, "Paprica", 0), (1.88, "Linho", -12)):
        partes.append(_bloco((x, -0.43, 0.375), (0.07, 0.24, 0.22), cor, 0.003, (0, angulo, 0)))
    return _juntar("Sala_Rack", partes)


def _televisor():
    caixa = _juntar("Sala_TV", [
        _bloco((2.5, -0.35, 1.22), (1.56, 0.078, 0.91), "Grafite"),
        _bloco((2.5, -0.35, 0.72), (0.12, 0.085, 0.17), "Grafite"),
        _bloco((2.5, -0.35, 0.655), (0.45, 0.22, 0.04), "Grafite"),
    ])
    tela = [_bloco((2.5, -0.393, 1.228), (1.47, 0.012, 0.80), "Grafite")]
    return caixa, _juntar("Sala_TV_ImagemLigada", tela)


def sala():
    """Cria a sala e devolve suas malhas independentes em coordenadas locais."""
    tapete = [_bloco((2.5, -1.78, 0.01), (2.64, 1.32, 0.02), "Argila", 0.009)]
    for x in (1.39, 1.47, 3.53, 3.61):
        tapete.append(_bloco((x, -1.78, 0.021), (0.036, 1.28, 0.002), "Palha"))
    return [_sofa(), _rack(), *_televisor(), _juntar("Sala_Tapete", tapete)]


def _cama():
    partes = [
        _bloco((2.43, -1.24, 0.30), (1.84, 2.14, 0.29), "Carvalho", 0.047),
        _bloco((2.43, -0.19, 0.56), (1.93, 0.12, 0.99), "Nogueira", 0.046),
        _bloco((2.43, -1.26, 0.52), (1.76, 2.01, 0.23), "Linho", 0.075),
        _bloco((2.43, -1.54, 0.64), (1.8, 1.52, 0.17), "Eucalipto", 0.057),
        _bloco((2.43, -0.91, 0.724), (1.79, 0.22, 0.035), "Salvia", 0.015),
        _bloco((2.43, -1.99, 0.731), (1.78, 0.32, 0.037), "Paprica", 0.015),
    ]
    for x in (1.65, 3.21):
        for y in (-0.34, -2.16):
            partes.append(_bloco((x, y, 0.09), (0.11, 0.12, 0.18), "Nogueira", 0.012))
    for x, angulo in ((2.00, -3), (2.85, 3)):
        partes.append(_bloco((x, -0.55, 0.68), (0.71, 0.39, 0.14), "Linho", 0.055, (0, 0, angulo)))
    return _juntar("Quarto_Cama", partes)


def quarto():
    """Cria o quarto, mantendo a cúpula e o interruptor da luminária acessíveis."""
    x, y = 3.90, -0.47
    criado = [
        _bloco((x, y, 0.46), (0.66, 0.50, 0.37), "Carvalho", 0.026),
        _bloco((x, y - 0.25, 0.46), (0.59, 0.035, 0.26), "Palha", 0.01),
        _bloco((x, y - 0.28, 0.48), (0.12, 0.032, 0.022), "Nogueira", 0.008),
    ]
    for px in (x - 0.25, x + 0.25):
        for py in (y - 0.17, y + 0.17):
            criado.append(_tronco((px, py, 0.145), 0.033, 0.05, 0.29, "Nogueira", 8))
    base = _juntar("Quarto_Luminaria", [
        _bloco((x, y, 0.67), (0.28, 0.28, 0.04), "Nogueira"),
        _bloco((x, y, 0.79), (0.085, 0.085, 0.20), "Nogueira"),
    ])
    cupula = _juntar("Quarto_Luminaria_Cupula", [
        _bloco((x, y, 0.925), (0.4, 0.4, 0.03), "Linho"),
        _bloco((x, y, 1.055), (0.336, 0.336, 0.23), "Linho"),
        _bloco((x, y, 1.185), (0.28, 0.28, 0.03), "Linho"),
    ])
    comando = _juntar("Quarto_Luminaria_Interruptor", [
        _bloco((x, y - 0.102, 0.699), (0.055, 0.04, 0.017), "Grafite")
    ])
    return [_cama(), _juntar("Quarto_Criado", criado), base, cupula, comando]
