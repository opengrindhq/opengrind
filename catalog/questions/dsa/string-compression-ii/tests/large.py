"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    s = "".join("abc"[rng.int(0, 2)] for _ in range(N))
    return {"s": s, "k": rng.int(0, N)}


def runs(rng):
    s = ""
    while len(s) < N:
        s += LETTERS[rng.int(0, 25)] * rng.int(1, 6)
    return {"s": s[:N], "k": 30}


def long_run(rng):
    return {"s": "a" * N, "k": 0}


def alternating(rng):
    return {"s": "ab" * (N // 2), "k": N // 2}
