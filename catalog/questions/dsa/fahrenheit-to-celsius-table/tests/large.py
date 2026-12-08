"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def full_range(rng):
    return {"start": 1, "end": 10000, "step": 1}


def random_range(rng):
    start = rng.int(1, 10000)
    end = rng.int(start, 10000)
    step = rng.int(1, 50)
    return {"start": start, "end": end, "step": step}


def coarse_range(rng):
    start = rng.int(1, 50)
    return {"start": start, "end": 10000, "step": 49}
