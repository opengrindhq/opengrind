# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def random_grid(rng):
    return {'grid': [[rng.int(0, 1) for _ in range(100)] for _ in range(100)]}

def full_grid(rng):
    return {'grid': [[1] * 100 for _ in range(100)]}

def sparse_grid(rng):
    return {'grid': [[1 if rng.int(0, 9) < 3 else 0 for _ in range(100)] for _ in range(100)]}
