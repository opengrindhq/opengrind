"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LOWER = "abcdefghijklmnopqrstuvwxyz"
UPPER = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
ALPHABET = LOWER + UPPER


def random_letters(rng):
    return {"s": "".join([ALPHABET[rng.int(0, 51)] for _ in range(N)])}


def mostly_pairs(rng):
    # Each block is either one lowercase letter or a letter followed by its other case.
    out = []
    while len(out) < N:
        i = rng.int(0, 25)
        out.append(LOWER[i])
        if rng.int(0, 3) != 0:
            out.append(UPPER[i])
    return {"s": "".join(out[:N])}


def lowercase_only(rng):
    return {"s": "".join([LOWER[rng.int(0, 25)] for _ in range(N)])}
