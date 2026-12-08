"""Generators for large tests. Each takes the harness's seeded `rng` and returns arguments by name."""


def max_grid_all_water(rng):
    return {"grid": [[10] * 10 for _ in range(10)]}


def max_grid_checkerboard(rng):
    return {"grid": [[10 if (r + c) % 2 == 0 else 0 for c in range(10)] for r in range(10)]}


def max_grid_random(rng):
    return {"grid": [[rng.int(0, 10) for _ in range(10)] for _ in range(10)]}
