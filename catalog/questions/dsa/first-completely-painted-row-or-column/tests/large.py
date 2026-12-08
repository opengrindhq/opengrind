"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _shuffled(rng, m, n):
    mat_values = list(range(1, m * n + 1))
    rng.shuffle(mat_values)
    mat = [mat_values[r * n:(r + 1) * n] for r in range(m)]
    arr = list(range(1, m * n + 1))
    rng.shuffle(arr)
    return {"arr": arr, "mat": mat}


def square_random(rng):
    return _shuffled(rng, 316, 316)


def wide_random(rng):
    return _shuffled(rng, 4, 25_000)


def tall_random(rng):
    return _shuffled(rng, 25_000, 4)
