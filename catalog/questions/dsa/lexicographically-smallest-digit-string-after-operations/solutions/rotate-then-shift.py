from math import gcd


def find_lex_smallest_string(s: str, a: int, b: int) -> str:
    n = len(s)
    step = gcd(b, n)
    unit = gcd(a, 10)
    shifts = range(0, 10, unit)
    # An odd rotation moves digits between the even and odd positions, so the even positions can be shifted too.
    even_shifts = shifts if b % 2 == 1 else [0]
    best = None
    for turn in range(0, n, step):
        rotated = s[n - turn:] + s[:n - turn]
        for even_add in even_shifts:
            for odd_add in shifts:
                cand = ''.join(str((int(d) + (even_add if i % 2 == 0 else odd_add)) % 10) for i, d in enumerate(rotated))
                if best is None or cand < best:
                    best = cand
    return best
