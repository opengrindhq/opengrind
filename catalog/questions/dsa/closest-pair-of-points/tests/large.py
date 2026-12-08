# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_field(rng):
    return {"points": [[rng.int(-100_000, 100_000), rng.int(-100_000, 100_000)] for _ in range(N)]}


def line_max(rng):
    # Every point on one horizontal line, two apart in x, shuffled into no particular order.
    pts = [[-100_000 + 2 * i, 0] for i in range(N)]
    rng.shuffle(pts)
    return {"points": pts}


def grid_max(rng):
    # A lattice of points 630 apart, shuffled.
    pts = [[-100_000 + (i % 317) * 630, -100_000 + (i // 317) * 630] for i in range(N)]
    rng.shuffle(pts)
    return {"points": pts}
