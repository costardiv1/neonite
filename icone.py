# Desenha o icone.ico: mostrador amarelo com efeito glitch em fundo escuro.
import math, os
from PIL import Image, ImageDraw, ImageFilter
aqui = os.path.dirname(os.path.abspath(__file__))

def forma(n, peq):
    """Aro e ponteiros, em escala de cinza."""
    m = Image.new('L', (n, n), 0); d = ImageDraw.Draw(m)
    c = n / 2; r = n * (.36 if peq else .33); w = n * (.105 if peq else .075)
    d.arc((c - r, c - r, c + r, c + r), 0, 360, 255, round(w))
    for ang, comp in ((-90, .23 if peq else .215), (0 if peq else 28, .17 if peq else .16)):
        a = math.radians(ang); x, y = c + n * comp * math.cos(a), c + n * comp * math.sin(a)
        d.line((c, c, x, y), 255, round(w))
        for px, py in ((c, c), (x, y)): d.ellipse((px - w / 2, py - w / 2, px + w / 2, py + w / 2), 255)
    if not peq:  # faixa deslocada, como uma falha de sinal
        y0, y1 = round(n * .60), round(n * .675); faixa = m.crop((0, y0, n, y1))
        m.paste(0, (0, y0, n, y1)); m.paste(faixa, (round(n * .045), y0))
    return m

def icone(t):
    k = max(4, 1024 // t); n = t * k; peq = t <= 32
    im = Image.new('RGBA', (n, n), (0, 0, 0, 0))
    fundo = Image.new('RGBA', (1, 256))
    for y in range(256):
        f = y / 255; fundo.putpixel((0, y), (round(24 - 16 * f), round(52 - 36 * f), round(70 - 44 * f), 255))
    fundo = fundo.resize((n, n))
    mb = Image.new('L', (n, n), 0); b = n * .03
    ImageDraw.Draw(mb).rounded_rectangle((b, b, n - b, n - b), n * .22, 255)
    im.paste(fundo, (0, 0), mb)
    m = forma(n, peq)
    if not peq:
        luz = Image.new('RGBA', (n, n), (252, 238, 10, 0)); luz.putalpha(m.filter(ImageFilter.GaussianBlur(n * .045)).point(lambda v: int(v * .45)))
        im = Image.composite(Image.alpha_composite(im, luz), im, mb)
    s = round(n * (.035 if peq else .018))
    for cor, dx in (((255, 0, 60, 255), -s), ((0, 229, 255, 255), s), ((252, 238, 10, 255), 0)):
        im.paste(Image.new('RGBA', (n, n), cor), (dx, 0), m)
    return im.resize((t, t), Image.LANCZOS)

tam = [256, 128, 64, 48, 40, 32, 24, 20, 16]
fig = [icone(t) for t in tam]
fig[0].save(os.path.join(aqui, 'icone.ico'), sizes=[(t, t) for t in tam], append_images=fig[1:])
fig[0].save(os.path.join(aqui, 'icone.png'))
