"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pattern(rng):
    # Random text of two letters, and a random pattern of letters, dots and stars at the length limit.
    s = "".join("ab"[rng.int(0, 1)] for _ in range(20))
    p = ""
    while len(p) < 20:
        p += "ab."[rng.int(0, 2)]
        if len(p) < 20 and rng.int(0, 1) == 1:
            p += "*"
    return {"s": s, "p": p}


def matching_pattern(rng):
    # The pattern is the text with some letters swapped for dots, so it matches at the length limit.
    s = "".join("ab"[rng.int(0, 1)] for _ in range(20))
    p = "".join("." if rng.int(0, 2) == 0 else c for c in s)
    return {"s": s, "p": p}
