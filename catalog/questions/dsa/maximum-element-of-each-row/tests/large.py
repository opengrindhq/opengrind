"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_grid(rng):
    return {"grid": [[rng.int(-10000, 10000) for _ in range(200)] for _ in range(1000)]}


def rising_grid(rng):
    # Each row climbs, so its largest value is its last cell.
    return {"grid": [[r * 1000 + c for c in range(200)] for r in range(1000)]}


def negative_grid(rng):
    return {"grid": [[rng.int(-1000000000, -1) for _ in range(200)] for _ in range(1000)]}
