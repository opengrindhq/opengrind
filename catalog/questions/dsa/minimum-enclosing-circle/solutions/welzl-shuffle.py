import math
import random


def min_enclosing_circle(xs: list[int], ys: list[int]) -> list[float]:
    pts = [(float(x), float(y)) for x, y in zip(xs, ys)]
    random.Random(7).shuffle(pts)
    eps = 1e-7
    cx, cy = pts[0]
    r = 0.0
    for i in range(1, len(pts)):
        px, py = pts[i]
        dist = math.hypot(px - cx, py - cy)
        if dist <= r + eps:
            continue
        cx, cy, r = px, py, 0.0
        for j in range(i):
            qx, qy = pts[j]
            dist = math.hypot(qx - cx, qy - cy)
            if dist <= r + eps:
                continue
            cx, cy = (px + qx) / 2, (py + qy) / 2
            r = math.hypot(px - qx, py - qy) / 2
            for k in range(j):
                sx, sy = pts[k]
                dist = math.hypot(sx - cx, sy - cy)
                if dist <= r + eps:
                    continue
                d = 2 * (px * (qy - sy) + qx * (sy - py) + sx * (py - qy))
                if abs(d) < 1e-12:
                    continue
                a2, b2, c2 = px * px + py * py, qx * qx + qy * qy, sx * sx + sy * sy
                cx = (a2 * (qy - sy) + b2 * (sy - py) + c2 * (py - qy)) / d
                cy = (a2 * (sx - qx) + b2 * (px - sx) + c2 * (qx - px)) / d
                r = math.hypot(px - cx, py - cy)
    return [cx, cy, r]
