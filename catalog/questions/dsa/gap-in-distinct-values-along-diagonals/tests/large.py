"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 50
N = 50


def random_grid(rng):
    # Values anywhere from 1 to 50, so repeats on a diagonal are common but not everywhere.
    return {"grid": [[rng.int(1, 50) for _ in range(N)] for _ in range(M)]}


def few_values_grid(rng):
    # Only the values 1, 2 and 3: nearly every diagonal repeats a value many times.
    return {"grid": [[rng.int(1, 3) for _ in range(N)] for _ in range(M)]}


def ramp_grid(rng):
    # A regular pattern: values climb along rows and columns and wrap past 50.
    return {"grid": [[(r * 3 + c * 7) % 50 + 1 for c in range(N)] for r in range(M)]}
