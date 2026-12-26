import sys


def print_series(n: int, k: int) -> list[int]:
    # Wrong on purpose: the descent turns only on a value below zero, so it goes past a bottom of exactly zero.
    sys.setrecursionlimit(10000)
    out = []

    def walk(x, falling):
        if falling:
            out.append(x)
            if x < 0:
                walk(x + k, False)
            else:
                walk(x - k, True)
        else:
            if x > n:
                return
            out.append(x)
            walk(x + k, False)

    walk(n, True)
    return out
