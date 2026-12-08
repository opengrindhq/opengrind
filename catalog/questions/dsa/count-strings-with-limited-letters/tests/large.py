# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def max_n(rng):
    # The largest allowed length.
    return {"n": 3000}


def random_n(rng):
    # A length near the top of the range, drawn from the seeded generator.
    return {"n": rng.int(2500, 2999)}


def mod_wrap(rng):
    # Big enough that the exact count passes the modulus.
    return {"n": 2000}
