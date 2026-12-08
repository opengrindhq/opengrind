N = 100_000


def random_terms(rng):
    # Random signs and degrees, so many terms share a degree and some cancel.
    return {'coefficients': [rng.int(-100_000, 100_000) for _ in range(N)], 'degrees': [rng.int(0, 100_000) for _ in range(N)]}


def overflow_row(rng):
    # Every term adds into degree 0: the total is 10,000,000,000, past 32 bits.
    return {'coefficients': [100_000] * N, 'degrees': [0] * N}


def distinct_terms(rng):
    # Every degree from 0 to 99,999 once, in shuffled order, so nothing combines.
    degrees = list(range(N))
    rng.shuffle(degrees)
    return {'coefficients': [rng.int(-100_000, 100_000) for _ in range(N)], 'degrees': degrees}
