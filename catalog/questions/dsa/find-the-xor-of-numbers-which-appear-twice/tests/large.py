"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def paired_max(rng):
    # Fifty numbers: twenty-five values, each one appearing exactly twice.
    values = rng.sample(list(range(1, 51)), 25)
    nums = values + values
    rng.shuffle(nums)
    return {"nums": nums}


def mixed_max(rng):
    # Fifty numbers: seventeen pairs and sixteen singles, all in a shuffled order.
    chosen = rng.sample(list(range(1, 51)), 33)
    nums = chosen[:17] + chosen[:17] + chosen[17:]
    rng.shuffle(nums)
    return {"nums": nums}
