import math


def dft(x: list[float]) -> list[float]:
    # Wrong on purpose: the positive angle gives the complex conjugate of the right answer.
    n = len(x)
    out = []
    for k in range(n):
        re = 0.0
        im = 0.0
        for t in range(n):
            angle = 2 * math.pi * k * t / n
            re += x[t] * math.cos(angle)
            im += x[t] * math.sin(angle)
        out.append(re)
        out.append(im)
    return out
