# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def max_limit(rng):
    return {"n": 100_000_000}


def random_big(rng):
    return {"n": rng.int(50_000_000, 99_999_999)}


def random_mid(rng):
    return {"n": rng.int(100_000, 9_999_999)}
