"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50
SIDE = 51  # coordinates run from 0 to 50


def random_points(rng):
    # Sample distinct cells of the 51 by 51 grid, so no two points repeat.
    cells = rng.sample(list(range(SIDE * SIDE)), N)
    return {"points": [[c // SIDE, c % SIDE] for c in cells]}


def falling_points(rng):
    # Points on one falling diagonal: only neighbours on the line form a pair, every other pair is blocked.
    return {"points": [[i, N - 1 - i] for i in range(N)]}


def cross_points(rng):
    # Half the points share one row and half share one column, through the middle; many pairs are flat segments.
    xs = rng.sample(list(range(SIDE)), 25)
    ys = rng.sample([y for y in range(SIDE) if y != 25], 25)
    return {"points": [[x, 25] for x in xs] + [[25, y] for y in ys]}
