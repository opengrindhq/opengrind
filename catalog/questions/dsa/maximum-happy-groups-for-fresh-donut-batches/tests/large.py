"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30


def random_groups(rng):
    return {"batch_size": rng.int(2, 9), "groups": [rng.int(1, 10 ** 9) for _ in range(N)]}


def mixed_residue_groups(rng):
    # Every group is a whole number of batches plus 1 to 8 donuts, so the leftovers keep changing.
    return {"batch_size": 9, "groups": [9 * rng.int(1, 10 ** 8) + rng.int(1, 8) for _ in range(N)]}


def all_max_groups(rng):
    return {"batch_size": 9, "groups": [10 ** 9] * N}
