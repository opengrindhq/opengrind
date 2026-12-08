# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 500


def random_row(rng):
    return {'nums': [rng.int(0, 1500) for _ in range(N)]}


def spread_row(rng):
    # Values spread over the whole range, in shuffled order.
    vals = [i * 1500 // (N - 1) for i in range(N)]
    rng.shuffle(vals)
    return {'nums': vals}


def full_row(rng):
    # Every entry at the limit, so every triplet gives the same value.
    return {'nums': [1500] * N}
