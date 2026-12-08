"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_grid(rng):
    # Every height from 0 to N * N - 1 once, scattered at random.
    values = list(range(N * N))
    rng.shuffle(values)
    return {"grid": [values[r * N:(r + 1) * N] for r in range(N)]}


def row_major(rng):
    # Heights rise along each row and from row to row, so the far corner holds the largest height.
    return {"grid": [[r * N + c for c in range(N)] for r in range(N)]}


def zigzag(rng):
    # Every other row runs the other way, so a route along the rows has to double back at each end.
    return {"grid": [[r * N + (c if r % 2 == 0 else N - 1 - c) for c in range(N)] for r in range(N)]}
