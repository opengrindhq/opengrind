# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def coprime_full(rng):
    # The whole range from 1 to 100,000 with g = 1.
    return {"low": 1, "high": 100_000, "g": 1}


def random_range(rng):
    low = rng.int(1, 50_000)
    high = rng.int(90_000, 100_000)
    g = rng.int(1, 30)
    return {"low": low, "high": high, "g": g}


def even_range(rng):
    # Every even number up to 100,000, so many pairs share gcd 2.
    return {"low": 2, "high": 100_000, "g": 2}
