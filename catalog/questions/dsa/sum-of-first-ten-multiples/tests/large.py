# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def top_n(rng):
    return {"n": 1000}


def random_n(rng):
    return {"n": rng.int(101, 200)}
