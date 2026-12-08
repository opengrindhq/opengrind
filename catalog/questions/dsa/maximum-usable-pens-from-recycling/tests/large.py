# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def large_random(rng):
    return {"n": rng.int(900000000, 1000000000), "r": rng.int(0, 1000000000), "k": rng.int(1, 1000000000), "c": rng.int(1, 1000000000)}


def large_max(rng):
    # Every value at its limit: the largest products and sums the function can meet.
    return {"n": 1000000000, "r": 1000000000, "k": 1000000000, "c": 1000000000}


def large_cheap(rng):
    # Many pens and cheap refills, with a little money to start.
    return {"n": rng.int(100000000, 1000000000), "r": rng.int(0, 1000000), "k": 1, "c": 1000000}
