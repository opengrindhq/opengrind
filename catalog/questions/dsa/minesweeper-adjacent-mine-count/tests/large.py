"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

SIZE = 300


def random_grid(rng):
    return {"grid": [["x" if rng.int(0, 9) < 3 else "." for _ in range(SIZE)] for _ in range(SIZE)]}


def all_safe_grid(rng):
    return {"grid": [["." for _ in range(SIZE)] for _ in range(SIZE)]}


def checker_grid(rng):
    # A mine on every third anti-diagonal (r + c divisible by 3), a regular pattern where mines on the same anti-diagonal touch.
    return {"grid": [["x" if (r + c) % 3 == 0 else "." for c in range(SIZE)] for r in range(SIZE)]}
