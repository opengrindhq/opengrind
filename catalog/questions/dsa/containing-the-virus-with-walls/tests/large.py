"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIDE = 50


def _grid(rng, rows, cols, one_in):
    # Each cell is infected with probability 1 / one_in.
    return [[1 if rng.int(1, one_in) == 1 else 0 for _ in range(cols)] for _ in range(rows)]


def contain_random_small(rng):
    return {"is_infected": _grid(rng, rng.int(2, 8), rng.int(2, 8), 3)}


def contain_full_random(rng):
    # The largest grid, about a quarter infected: big regions merge and split over many days.
    return {"is_infected": _grid(rng, SIDE, SIDE, 4)}


def contain_checker(rng):
    # A checkerboard of isolated infected cells: almost every clean cell is threatened by up to four regions.
    return {"is_infected": [[1 if (r + c) % 2 == 0 else 0 for c in range(SIDE)] for r in range(SIDE)]}


def contain_sparse(rng):
    # The largest grid with few infected cells, so most regions are small and far apart.
    return {"is_infected": _grid(rng, SIDE, SIDE, 10)}
