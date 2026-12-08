"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_list(rng):
    return {"nums": [rng.int(1, 10000) for _ in range(40000)]}


def residue_ones(rng):
    # Every value leaves remainder 1 when divided by three, so no single number is a safe drop.
    return {"nums": [3 * rng.int(0, 3333) + 1 for _ in range(40000)]}


def all_max(rng):
    return {"nums": [10000] * 40000}
