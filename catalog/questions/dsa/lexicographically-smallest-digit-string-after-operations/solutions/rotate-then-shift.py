from math import gcd


def find_lex_smallest_string(s: str, a: int, b: int) -> str:
    n = len(s)
    step = gcd(b, n)
    unit = gcd(a, 10)
    shifts = range(0, 10, unit)
    best = None
    for r in range(0, n, step):
        rotated = s[n - r:] + s[:n - r]
        # An odd rotation moves digits between the even and odd positions, so the even positions can be shifted too.
        even_shifts = shifts if b % 2 == 1 else [0]
        for c0 in even_shifts:
            for c1 in shifts:
                cand = ''.join(str((int(d) + (c0 if i % 2 == 0 else c1)) % 10) for i, d in enumerate(rotated))
                if best is None or cand < best:
                    best = cand
    return best
