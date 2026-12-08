"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_values(rng):
    # Fifty different values picked at random from 1 to 100, in random order.
    return {"nums": rng.sample(range(1, 101), 50)}


def stepping_values(rng):
    # Fifty even values falling from 100 to 2, so the lists keep trading places as the last values change.
    return {"nums": [100 - 2 * i for i in range(50)]}
