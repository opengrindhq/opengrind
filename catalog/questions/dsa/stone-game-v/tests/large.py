"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def all_max(rng):
    # Every stone at the limit, so every cut is a tie or close to one.
    return {"stone_value": [10**6] * N}


def random_row(rng):
    return {"stone_value": [rng.int(1, 10**6) for _ in range(N)]}


def tiny_values_row(rng):
    # Few distinct values make many cuts tie.
    return {"stone_value": [rng.int(1, 3) for _ in range(N)]}
