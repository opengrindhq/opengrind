"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_mix(rng):
    # A star is only placed while a letter is still waiting to its left, so every star can be paired.
    out = []
    waiting = 0
    for _ in range(N):
        if waiting > 0 and rng.int(0, 2) == 0:
            out.append("*")
            waiting -= 1
        else:
            out.append(chr(97 + rng.int(0, 25)))
            waiting += 1
    return {"s": "".join(out)}


def letters_then_stars(rng):
    half = N // 2
    return {"s": "".join(chr(97 + rng.int(0, 25)) for _ in range(half)) + "*" * half}


def alternating_pairs(rng):
    return {"s": "".join(chr(97 + rng.int(0, 25)) + "*" for _ in range(N // 2))}
