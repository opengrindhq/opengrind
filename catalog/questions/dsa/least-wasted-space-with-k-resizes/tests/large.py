"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_needs(rng):
    # Two hundred random needs and about half as many resizes as times.
    nums = [rng.int(1, 1000000) for _ in range(200)]
    return {"nums": nums, "k": 100}


def no_resize_needs(rng):
    # Two hundred random needs with no resize allowed: one size has to cover the whole run.
    nums = [rng.int(1, 1000000) for _ in range(200)]
    return {"nums": nums, "k": 0}


def ramp_needs(rng):
    # Needs climb in even steps from 5,000 to 1,000,000.
    nums = [5000 * (i + 1) for i in range(200)]
    return {"nums": nums, "k": 20}
