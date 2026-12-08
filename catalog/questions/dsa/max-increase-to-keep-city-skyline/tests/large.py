"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def random_city(rng):
    return {"grid": [[rng.int(0, 100) for _ in range(N)] for _ in range(N)]}


def sparse_peaks(rng):
    # Mostly empty lots, with 60 random towers scattered over the city.
    grid = [[0] * N for _ in range(N)]
    for _ in range(60):
        grid[rng.int(0, N - 1)][rng.int(0, N - 1)] = rng.int(1, 100)
    return {"grid": grid}


def one_hole(rng):
    # Every building at the limit of 100 except one empty lot in the corner.
    grid = [[100] * N for _ in range(N)]
    grid[0][0] = 0
    return {"grid": grid}


def ramp(rng):
    # A fixed pattern that rises and wraps, so no row or column is the same.
    return {"grid": [[(r * 37 + c * 11) % 101 for c in range(N)] for r in range(N)]}
