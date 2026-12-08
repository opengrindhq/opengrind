"""Generators for large tests. Each takes the harness's seeded `rng` and returns arguments by name."""


def max_time(rng):
    return {"hour": 12, "minutes": 59}


def min_time(rng):
    return {"hour": 1, "minutes": 5}


def random_time(rng):
    return {"hour": rng.int(3, 10), "minutes": rng.int(10, 40)}
