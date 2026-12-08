"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_row(rng):
    return {"energy": [rng.int(-1000, 1000) for _ in range(N)], "k": 1}


def negative_row(rng):
    # Every magician loses energy, so the best walk is the one that loses least.
    return {"energy": [rng.int(-1000, -900) for _ in range(N)], "k": rng.int(2, 9)}


def full_row(rng):
    # Every magician gives the most energy allowed, on one long walk from the first magician.
    return {"energy": [1000] * N, "k": 1}
