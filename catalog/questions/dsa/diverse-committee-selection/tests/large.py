# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

LIMIT = 100_000


def random_pair(rng):
    return {"men": rng.int(0, LIMIT), "women": rng.int(0, LIMIT)}


def full_pair(rng):
    # Both sides at the limit: the largest counts the checker has to produce.
    return {"men": LIMIT, "women": LIMIT}


def skewed_pair(rng):
    return {"men": LIMIT, "women": 1}
