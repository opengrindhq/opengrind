# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def max_sum(rng):
    return {"n": 10000, "q": 1}


def max_product(rng):
    return {"n": 10000, "q": 2}


def random_large(rng):
    return {"n": rng.int(9001, 9998), "q": rng.int(1, 2)}
