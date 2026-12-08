"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 80_000_000
N = 200_000


def small_points(rng):
    # Up to eight distinct points on a 7 by 7 grid, so shared sides and blocked rectangles are common.
    count = rng.int(1, 8)
    cells = rng.sample(range(49), count)
    return {"x_coord": [c // 7 for c in cells], "y_coord": [c % 7 for c in cells]}


def big_lattice(rng):
    # 450 distinct x values and 450 distinct y values; 200,000 of the 202,500 crossings are points. Many
    # sides line up, and the empty rectangles are small.
    xs = rng.sample(range(LIMIT + 1), 450)
    ys = rng.sample(range(LIMIT + 1), 450)
    picks = rng.sample(range(450 * 450), N)
    return {"x_coord": [xs[p // 450] for p in picks], "y_coord": [ys[p % 450] for p in picks]}


def big_extremes(rng):
    # Points on the outer edges of the range, mixed with random points, all distinct.
    x_coord, y_coord, seen = [], [], set()
    while len(x_coord) < N:
        r = rng.int(0, 9)
        x = 0 if r == 0 else LIMIT if r == 1 else rng.int(0, LIMIT)
        y = 0 if r == 2 else LIMIT if r == 3 else rng.int(0, LIMIT)
        if (x, y) not in seen:
            seen.add((x, y))
            x_coord.append(x)
            y_coord.append(y)
    return {"x_coord": x_coord, "y_coord": y_coord}


def big_columns(rng):
    # 400 vertical lines with 500 random heights each, so most vertical sides have many candidates.
    x_coord, y_coord = [], []
    for x in rng.sample(range(LIMIT + 1), 400):
        for y in rng.sample(range(LIMIT + 1), 500):
            x_coord.append(x)
            y_coord.append(y)
    return {"x_coord": x_coord, "y_coord": y_coord}
