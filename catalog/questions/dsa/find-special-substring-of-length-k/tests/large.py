"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_runs(rng):
    s = "".join("ab"[rng.int(0, 1)] for _ in range(100))
    return {"s": s, "k": rng.int(2, 6)}


def all_a(rng):
    return {"s": "a" * 100, "k": 100}


def alternating(rng):
    return {"s": "ab" * 50, "k": 2}
