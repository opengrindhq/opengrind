# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def random_weights(rng):
    return {'weight': [rng.int(0, 1_000_000_000) for _ in range(N)]}


def zigzag_weights(rng):
    # Heavy entries alternate with light ones, so many pieces are valid.
    return {'weight': [rng.int(900_000_000, 1_000_000_000) if i % 2 == 0 else rng.int(0, 100_000_000) for i in range(N)]}


def all_equal_weights(rng):
    # Every entry is the largest allowed weight, so no piece is valid.
    return {'weight': [1_000_000_000] * N}
