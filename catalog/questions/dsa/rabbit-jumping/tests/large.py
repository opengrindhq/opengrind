# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

N = 3000


def random_factors(rng):
    # Random factors anywhere in the allowed range.
    return {"n": N, "factors": [rng.int(1, N) for _ in range(N)]}


def dense_factors(rng):
    # Many small factors, so most carrots are eaten and the factors repeat often.
    return {"n": N, "factors": [rng.int(1, 30) for _ in range(N)]}


def sparse_factors(rng):
    # Forty distinct large factors in shuffled order.
    factors = rng.sample(list(range(1, N + 1)), 40)
    rng.shuffle(factors)
    return {"n": N, "factors": factors}
