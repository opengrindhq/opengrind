import math


def dft(x: list[float]) -> list[float]:
    n = len(x)
    out = []
    for k in range(n):
        # One turn for this output: k parts of a circle cut into n, clockwise.
        turn_re = math.cos(-2 * math.pi * k / n)
        turn_im = math.sin(-2 * math.pi * k / n)
        total_re = 0.0
        total_im = 0.0
        for t in range(n):
            re = x[t]
            im = 0.0
            for _ in range(t):
                re, im = re * turn_re - im * turn_im, re * turn_im + im * turn_re
            total_re += re
            total_im += im
        out.append(total_re)
        out.append(total_im)
    return out
