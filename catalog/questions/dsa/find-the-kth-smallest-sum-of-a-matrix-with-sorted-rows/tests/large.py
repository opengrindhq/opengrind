"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_square(rng):
    mat = [sorted(rng.int(1, 5000) for _ in range(40)) for _ in range(40)]
    return {"mat": mat, "k": 200}


def capped_values(rng):
    mat = [sorted(5000 - rng.int(0, 3) for _ in range(40)) for _ in range(40)]
    return {"mat": mat, "k": 200}


def tall_thin(rng):
    mat = [[rng.int(1, 5000)] for _ in range(40)]
    return {"mat": mat, "k": 1}
