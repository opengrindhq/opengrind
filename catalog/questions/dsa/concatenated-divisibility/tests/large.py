# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_mix(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(10)], "k": rng.int(2, 100)}


def all_thousand(rng):
    # Every number at the value limit: every order works, and the answer is the input itself.
    return {"nums": [1000] * 10, "k": 100}


def random_small_k(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(10)], "k": rng.int(1, 4)}
