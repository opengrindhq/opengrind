"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def random_runs(rng):
    chars = []
    while len(chars) < N:
        letter = chr(rng.int(97, 122))
        chars.extend([letter] * rng.int(1, 15))
    return {"chars": chars[:N]}


def all_same(rng):
    return {"chars": ["k"] * N}


def alternating(rng):
    return {"chars": ["a" if i % 2 == 0 else "b" for i in range(N)]}
