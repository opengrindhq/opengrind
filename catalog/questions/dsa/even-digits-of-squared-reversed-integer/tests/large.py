# Each large test takes the seeded rng and returns its arguments.
def big_random_a(rng):
    return {"n": rng.int(100000, 1000000)}


def big_random_b(rng):
    return {"n": rng.int(1, 999999)}
