"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def fast_and_slow(rng):
    # Half the buses are as fast as possible, half are as slow as possible.
    return {"time": [1] * 50000 + [10000000] * 50000, "total_trips": 10000000}


def random_long(rng):
    return {"time": [rng.int(1, 10000000) for _ in range(100000)], "total_trips": 10000000}


def all_slow_long(rng):
    return {"time": [10000000] * 100000, "total_trips": 10000000}
