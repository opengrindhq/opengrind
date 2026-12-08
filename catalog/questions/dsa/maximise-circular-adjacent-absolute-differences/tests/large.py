N = 5000


def random_big(rng):
    return {'arr': [rng.int(1, 100000) for _ in range(N)]}


def spread_big(rng):
    # Spread values, shuffled so the input order carries no pattern.
    values = [i * 20 + 1 for i in range(N)]
    rng.shuffle(values)
    return {'arr': values}


def full_big(rng):
    # Every element at the limit: all gaps are zero.
    return {'arr': [100000] * N}
