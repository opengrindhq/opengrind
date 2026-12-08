"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500
SIDE = 40_001


def random_grid(rng):
    # 500 points on a 30 by 30 grid of random x and y values, so rectangles are everywhere.
    xs = rng.sample(range(SIDE), 30)
    ys = rng.sample(range(SIDE), 30)
    cells = rng.sample(range(900), N)
    return {"points": [[xs[c // 30], ys[c % 30]] for c in cells]}


def sparse_random(rng):
    # 500 different points scattered across the whole plane, so most have no rectangle at all.
    cells = rng.sample(range(SIDE * SIDE), N)
    return {"points": [[c // SIDE, c % SIDE] for c in cells]}
