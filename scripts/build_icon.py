"""Draws package/thunderstore/icon.png (256x256, the size Thunderstore asks for)."""
from pathlib import Path

from PIL import Image, ImageDraw

S, K = 256, 4  # drawn at 4x and scaled down, for smooth edges
INK = (10, 12, 16, 255)
img = Image.new("RGBA", (S * K, S * K), (38, 44, 52, 255))
d = ImageDraw.Draw(img)


def xy(pts):
    return [(x * K, y * K) for x, y in pts]


def stroke(pts, color, w, border=10):
    """Bright line over a dark border, with round ends."""
    for c, width in ((INK, w + border), (color, w)):
        d.line(xy(pts), fill=c, width=round(width * K), joint="curve")
        for x, y in (pts[0], pts[-1]):
            r = width / 2
            d.ellipse(xy([(x - r, y - r), (x + r, y + r)]), fill=c)


def shape(pts, color):
    d.polygon(xy(pts), fill=color, outline=INK, width=5 * K)


def ring(cx, cy, rx, color, w, ry=None, start=0, end=360):
    """Ring of width w centred on the radius, over a dark border."""
    ry = rx if ry is None else ry
    for c, width in ((INK, w + 10), (color, w)):
        ax, ay = rx + width / 2, ry + width / 2
        d.arc(xy([(cx - ax, cy - ay), (cx + ax, cy + ay)]), start, end, fill=c, width=round(width * K))


# map grid
for i in range(0, S, 32):
    d.line(xy([(i, 0), (i, S)]), fill=(52, 60, 70, 255), width=2 * K)
    d.line(xy([(0, i), (S, i)]), fill=(52, 60, 70, 255), width=2 * K)

ORANGE = (240, 150, 60, 255)
WHITE = (236, 239, 244, 255)

# eat range ring on the ground, small landing ring in its middle
ring(128, 194, 100, ORANGE, 14, ry=42)
ring(128, 194, 34, WHITE, 11, ry=14)

# straight down, no throw
stroke([(128, 30), (128, 138)], WHITE, 18)
shape([(90, 128), (166, 128), (128, 184)], WHITE)

out = Path(__file__).resolve().parent.parent / "package" / "thunderstore" / "icon.png"
out.parent.mkdir(parents=True, exist_ok=True)
img.resize((S, S), Image.LANCZOS).save(out)
print(out)
