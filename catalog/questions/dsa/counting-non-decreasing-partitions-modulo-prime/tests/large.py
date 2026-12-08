# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 1000


def big_mid(rng):
    # Middle group counts at the largest total: the answers are far past the modulus.
    return {"n": N, "k": rng.int(300, 700)}


def big_random(rng):
    # Totals near the limit with a small group count.
    return {"n": rng.int(900, 1000), "k": rng.int(2, 50)}


def big_fixed(rng):
    # The largest total with half as many groups.
    return {"n": N, "k": 500}
