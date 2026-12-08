"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_bag(rng):
    ones = rng.int(0, 50)
    zeros = rng.int(0, 50)
    negs = rng.int(0, 50)
    return {"num_ones": ones, "num_zeros": zeros, "num_neg_ones": negs, "k": rng.int(0, ones + zeros + negs)}


def full_bag(rng):
    # Every kind at the largest count, and k takes the whole bag.
    return {"num_ones": 50, "num_zeros": 50, "num_neg_ones": 50, "k": 150}


def ones_and_negs(rng):
    # No zeros, so once the 1s run out every pick is a -1.
    return {"num_ones": 37, "num_zeros": 0, "num_neg_ones": 50, "k": 80}
