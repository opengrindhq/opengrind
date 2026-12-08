# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def large_max(rng):
    return {"n": 50, "m": 50, "k": 100}


def large_k_one(rng):
    return {"n": 50, "m": 50, "k": 1}


def large_random(rng):
    return {"n": rng.int(41, 49), "m": rng.int(41, 49), "k": rng.int(2, 99)}
