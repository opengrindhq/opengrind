# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_grid(rng):
    return {"grid": [[rng.int(0, 100) for _ in range(100)] for _ in range(100)]}


def full_grid(rng):
    return {"grid": [[100] * 100 for _ in range(100)]}


def staircase(rng):
    return {"grid": [[(r * 7 + c * 13) % 101 for c in range(100)] for r in range(100)]}
