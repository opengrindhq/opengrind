# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 200_000


def random_big(rng):
    k = rng.int(2, 1000)
    return {'arr': [rng.int(0, 1_000_000_000) for _ in range(N)], 'k': k}


def same_residue_big(rng):
    # Every value is a multiple of 1000, so every value has remainder 0 and every pair counts.
    k = 1000
    return {'arr': [k * rng.int(0, 1_000_000) for _ in range(N)], 'k': k}


def full_big(rng):
    # Every value at the limit, with K at the limit: every pair counts, the largest possible answer.
    return {'arr': [1_000_000_000] * N, 'k': 1_000_000_000}
