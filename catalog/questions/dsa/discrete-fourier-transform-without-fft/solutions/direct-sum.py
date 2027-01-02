import math


def dft(x: list[float]) -> list[float]:
    n = len(x)
    out = []
    for k in range(n):
        re = 0.0
        im = 0.0
        for t in range(n):
            parts = k * t
            angle = -2 * math.pi * parts / n
            re += x[t] * math.cos(angle)
            im += x[t] * math.sin(angle)
        out.append(re)
        out.append(im)
    return out
