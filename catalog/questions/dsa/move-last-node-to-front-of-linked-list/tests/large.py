N = 10000


def random_list(rng):
    return {"head": [rng.int(-10000, 10000) for _ in range(N)]}


def full_list(rng):
    # Alternating extremes: the largest values allowed, at the maximum length.
    return {"head": [10000 if i % 2 == 0 else -10000 for i in range(N)]}


def rising_list(rng):
    return {"head": [i - 5000 for i in range(N)]}
