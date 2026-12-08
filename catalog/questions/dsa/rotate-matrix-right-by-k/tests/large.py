# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 200


def random_grid(rng):
    mat = [[rng.int(1, 100000) for _ in range(N)] for _ in range(N)]
    return {'mat': mat, 'k': rng.int(1, 1000000000)}


def full_cycle_grid(rng):
    # Values run from 60001 to 100000, so the largest value sits at the limit; K is at its limit too.
    mat = [[100000 - (i * N + j) for j in range(N)] for i in range(N)]
    return {'mat': mat, 'k': 1000000000}


def tall_column_grid(rng):
    mat = [[rng.int(1, 100000)] for _ in range(N)]
    return {'mat': mat, 'k': rng.int(1, 1000000000)}
