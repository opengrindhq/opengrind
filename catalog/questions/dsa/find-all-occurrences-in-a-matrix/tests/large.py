# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

SIZE = 300


def random_grid(rng):
    matrix = [[rng.int(-10_000, 10_000) for _ in range(SIZE)] for _ in range(SIZE)]
    return {'matrix': matrix, 'target': rng.int(-10_000, 10_000)}


def full_grid(rng):
    return {'matrix': [[10_000] * SIZE for _ in range(SIZE)], 'target': 10_000}


def sparse_grid(rng):
    matrix = [[0] * SIZE for _ in range(SIZE)]
    for _ in range(40):
        matrix[rng.int(0, SIZE - 1)][rng.int(0, SIZE - 1)] = 7
    return {'matrix': matrix, 'target': 7}
