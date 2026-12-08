"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_pick(rng):
    return {"nums": [rng.int(-100000, 100000) for _ in range(1000)], "k": rng.int(1, 1000)}


def top_half_ramp(rng):
    # Values fall from 100000 by one each step, so the best 500 are the first 500 entries.
    return {"nums": [100000 - i for i in range(1000)], "k": 500}


def negative_big(rng):
    return {"nums": [-rng.int(1, 100000) for _ in range(1000)], "k": rng.int(2, 5)}
