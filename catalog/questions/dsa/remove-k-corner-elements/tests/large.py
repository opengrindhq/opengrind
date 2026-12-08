"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def large_random(rng):
    arr = [rng.int(0, 1000000) for _ in range(10000)]
    return {"arr": arr, "k": rng.int(0, 10000)}


def large_all_max(rng):
    return {"arr": [1000000] * 10000, "k": 5000}


def large_rising(rng):
    return {"arr": [i * 100 for i in range(10000)], "k": 1234}
