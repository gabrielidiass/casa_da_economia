"""Gera os móveis da cozinha e do banheiro em metros, encostados na parede local Y=0."""

import math

import bpy
from mathutils import Matrix, Vector


PALETA = {
    "Petroleo": (0.047, 0.17, 0.15),
    "Salvia": (0.19, 0.42, 0.32),
    "Marfim": (0.84, 0.77, 0.61),
    "Louca": (0.86, 0.88, 0.79),
    "Latão": (0.69, 0.43, 0.15),
    "Inox": (0.51, 0.62, 0.60),
    "Carvao": (0.033, 0.043, 0.046),
    "Vidro": (0.079, 0.14, 0.15),
    "Argila": (0.55, 0.21, 0.11),
    "Carvalho": (0.43, 0.25, 0.13),
    "Espelho": (0.47, 0.69, 0.71),
}


def _material(chave):
    nome = "Hidraulica_" + chave
    material = bpy.data.materials.get(nome)
    if material is None:
        material = bpy.data.materials.new(nome)
        material.use_nodes = True
        cor = (*PALETA[chave], 1)
        material.diffuse_color = cor
        bsdf = next(no for no in material.node_tree.nodes if no.type == "BSDF_PRINCIPLED")
        bsdf.inputs["Base Color"].default_value = cor
        bsdf.inputs["Metallic"].default_value = 0.55 if chave in {"Latão", "Inox", "Espelho"} else 0.0
        bsdf.inputs["Roughness"].default_value = 0.23 if chave in {"Louca", "Vidro", "Espelho"} else 0.5
    return material


def _raiz(nome):
    objeto = bpy.data.objects.new(nome, None)
    bpy.context.collection.objects.link(objeto)
    objeto.empty_display_size = 0.15
    return objeto


def _caixa(pos, dimensoes, acabamento, chanfro=0.007):
    bpy.ops.mesh.primitive_cube_add(size=1, location=pos)
    obj = bpy.context.object
    obj.data.transform(Matrix.Diagonal((*dimensoes, 1)))
    obj.data.materials.append(_material(acabamento))
    if chanfro:
        mod = obj.modifiers.new("Arestas", "BEVEL")
        mod.width = chanfro
        mod.segments = 1
        bpy.ops.object.modifier_apply(modifier=mod.name)
    return obj


def _cilindro(pos, raio, altura, acabamento, frente=False, lados=12):
    bpy.ops.mesh.primitive_cylinder_add(vertices=lados, radius=raio, depth=altura, location=pos)
    obj = bpy.context.object
    if frente:
        obj.data.transform(Matrix.Rotation(math.pi / 2, 4, "X"))
    obj.data.materials.append(_material(acabamento))
    return obj


def _unir(pecas, nome, raiz):
    bpy.ops.object.select_all(action="DESELECT")
    for peca in pecas:
        peca.select_set(True)
    obj = pecas[0]
    bpy.context.view_layer.objects.active = obj
    if len(pecas) > 1:
        bpy.ops.object.join()
    obj.name = nome
    obj.data.name = nome
    obj.parent = raiz
    return obj


def _perfil(camadas, acabamento, circular=True):
    """Constrói uma superfície fechada passando por anéis horizontais, inclusive o rebaixo da cuba."""
    lados = 16 if circular else 4
    if circular:
        forma = [(math.cos(2 * math.pi * i / lados), math.sin(2 * math.pi * i / lados)) for i in range(lados)]
    else:
        forma = [(-1, -1), (1, -1), (1, 1), (-1, 1)]
    vertices = [(x + a * rx, y + b * ry, z) for x, y, z, rx, ry in camadas for a, b in forma]
    faces = [tuple(reversed(range(lados)))]
    for camada in range(len(camadas) - 1):
        for i in range(lados):
            p = camada * lados
            j = (i + 1) % lados
            faces.append((p + i, p + j, p + j + lados, p + i + lados))
    faces.append(tuple(range(len(vertices) - lados, len(vertices))))
    malha = bpy.data.meshes.new("Perfil")
    malha.from_pydata(vertices, [], faces)
    malha.update()
    uv = malha.uv_layers.new(name="UVMap")
    for face in malha.polygons:
        eixo = max(range(3), key=lambda i: abs(face.normal[i]))
        for indice in face.loop_indices:
            ponto = malha.vertices[malha.loops[indice].vertex_index].co
            uv.data[indice].uv = tuple(ponto[i] for i in range(3) if i != eixo)
    obj = bpy.data.objects.new("Perfil", malha)
    bpy.context.collection.objects.link(obj)
    obj.data.materials.append(_material(acabamento))
    return obj


def _tubo(inicio, fim, raio, acabamento):
    a, b = Vector(inicio), Vector(fim)
    obj = _cilindro((a + b) / 2, raio, (b - a).length, acabamento)
    obj.data.transform((b - a).to_track_quat("Z", "Y").to_matrix().to_4x4())
    return obj


def _torneira(raiz, ambiente, x, y, z):
    pecas = [_caixa((x, y, z + .018), (.09, .09, .036), "Inox"),
             _caixa((x, y, z + .15), (.06, .06, .30), "Inox"),
             _caixa((x, y - .09, z + .28), (.06, .18, .06), "Inox"),
             _caixa((x, y - .18, z + .25), (.06, .06, .09), "Inox")]
    _unir(pecas, "Torneira_" + ambiente, raiz)
    eixo = (x + .105, y, z + .037)
    _unir([_caixa(eixo, (.04, .065, .05), "Latão"),
           _caixa((eixo[0], eixo[1], eixo[2] + .04), (.068, .13, .025), "Latão")],
          "Comando_Torneira_" + ambiente, raiz)


def cozinha():
    raiz = _raiz("Mobilia_Cozinha")
    gabinete = [_caixa((1.43, -.32, .075), (2.56, .50, .15), "Petroleo"),
                _caixa((1.43, -.32, .405), (2.68, .58, .59), "Petroleo")]
    for x in (.112, 2.748):
        gabinete.append(_caixa((x, -.32, .78), (.044, .58, .19), "Petroleo"))
    for i in range(4):
        x = .43 + i * .665
        gabinete.append(_caixa((x, -.609, .50), (.643, .065, .74), "Salvia", .012))
        gabinete.append(_caixa((x, -.661, .78), (.18, .043, .029), "Latão"))
    _unir(gabinete, "Balcao_Cozinha", raiz)
    x, y = 1.91, -.345
    tampo = _perfil([(x, y, .712, .292, .15), (x, y, .874, .355, .205),
                     (1.43, -.34, .874, 1.37, .32), (1.43, -.34, .93, 1.37, .32),
                     (x, y, .93, .36, .211), (x, y, .899, .341, .192),
                     (x, y, .724, .282, .14)], "Marfim", circular=False)
    tampo.data.materials.append(_material("Inox"))
    for face in list(tampo.data.polygons)[17:]:
        face.material_index = 1
    _unir([tampo, _cilindro((x, y, .726), .034, .004, "Inox")], "Pia_Cozinha", raiz)
    _torneira(raiz, "Cozinha", x, -.075, .93)
    x = 3.23
    fogao = [_caixa((x, -.34, .44), (.78, .64, .88), "Marfim", .02),
             _caixa((x, -.34, .90), (.80, .65, .05), "Carvao"),
             _caixa((x, -.667, .43), (.65, .027, .48), "Carvao", .014),
             _caixa((x, -.683, .43), (.53, .010, .34), "Vidro"),
             _caixa((x, -.713, .697), (.56, .07, .035), "Latão")]
    for ix in (-.18, .18):
        for iy in (-.15, .15):
            foco = (x + ix, -.34 + iy)
            fogao.append(_cilindro((*foco, .931), .118, .012, "Inox"))
            fogao.append(_cilindro((*foco, .945), .087, .019, "Carvao"))
    for i in range(4):
        fogao.append(_cilindro((x - .25 + i * .165, -.679, .802), .037, .039, "Petroleo", frente=True))
    _unir(fogao, "Fogao", raiz)
    prateleira = [_caixa((.85, -.14, 1.57), (1.52, .24, .046), "Carvalho")]
    for x, altura, cor in [(.42, .19, "Argila"), (.68, .235, "Marfim"), (.91, .155, "Salvia")]:
        prateleira.append(_perfil([(x, -.14, 1.594, .062, .062), (x, -.14, 1.61, .08, .08),
                                   (x, -.14, 1.594 + altura, .072, .072)], cor))
        prateleira.append(_cilindro((x, -.14, 1.608 + altura), .075, .026, "Carvalho"))
    _unir(prateleira, "Prateleira_Cozinha", raiz)
    return raiz


def banheiro():
    raiz = _raiz("Mobilia_Banheiro")
    x = .64
    vaso = [_perfil([(x, -.42, .007, .14, .19), (x, -.42, .06, .15, .20),
                     (x, -.43, .18, .115, .162), (x, -.475, .34, .199, .258),
                     (x, -.475, .412, .196, .256), (x, -.475, .419, .142, .193),
                     (x, -.475, .31, .114, .153), (x, -.461, .265, .073, .094)], "Louca"),
            _caixa((x, -.152, .50), (.394, .235, .50), "Louca", .023),
            _caixa((x, -.152, .766), (.405, .245, .04), "Marfim", .014),
            _cilindro((x, -.142, .789), .028, .009, "Inox")]
    _unir(vaso, "Vaso_Sanitario", raiz)
    x = 1.83
    lavatorio = [_caixa((x, -.239, .48), (.67, .42, .54), "Petroleo", .015),
                 _caixa((x, -.462, .48), (.64, .035, .51), "Salvia"),
                 _caixa((x, -.493, .65), (.16, .036, .026), "Latão"),
                 _perfil([(x, -.258, .746, .355, .238), (x, -.258, .89, .364, .24),
                          (x, -.29, .89, .278, .161), (x, -.29, .865, .263, .153),
                          (x, -.292, .77, .168, .092)], "Louca", circular=False),
                 _cilindro((x, -.292, .772), .023, .003, "Inox")]
    _unir(lavatorio, "Lavatorio_Banheiro", raiz)
    _torneira(raiz, "Banheiro", x, -.08, .89)
    _unir([_cilindro((x, -.052, 1.58), .29, .055, "Latão", frente=True, lados=32),
           _cilindro((x, -.083, 1.58), .268, .012, "Espelho", frente=True, lados=32)], "Espelho_Banheiro", raiz)
    x = 3.29
    chuveiro = [_caixa((x, -.535, .035), (1.08, 1.025, .07), "Louca", .021),
                _cilindro((x, -.54, .071), .044, .006, "Inox"),
                _caixa((x, -.038, 1.117), (.98, .06, 2.13), "Salvia", .012),
                _tubo((x, -.126, 1.06), (x, -.126, 2.03), .019, "Inox"),
                _tubo((x, -.126, 2.02), (x, -.51, 2.02), .019, "Inox"),
                _tubo((x, -.51, 2.03), (x, -.51, 1.973), .019, "Inox"),
                _cilindro((x, -.51, 1.958), .131, .041, "Inox", lados=16),
                _cilindro((x, -.51, 1.935), .113, .011, "Carvao", lados=16),
                _cilindro((x, -.113, 1.05), .076, .084, "Latão", frente=True),
                _caixa((x + .036, -.166, 1.05), (.126, .034, .027), "Carvao")]
    _unir(chuveiro, "Chuveiro", raiz)
    return raiz
