"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 3000


def random_full(rng):
    return {"arr": [rng.int(0, 100) for _ in range(N)], "target": rng.int(0, 300)}


def hundred_all(rng):
    # Every value at the limit: the count is about 4.5 billion, past the modulo.
    return {"arr": [100] * N, "target": 300}


def few_values(rng):
    # Three values only, so the counts are large and the answer runs past the modulo.
    return {"arr": [rng.int(0, 2) * 50 for _ in range(N)], "target": 150}
