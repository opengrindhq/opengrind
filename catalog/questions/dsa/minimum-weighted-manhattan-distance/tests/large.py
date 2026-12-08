# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_cloud(rng):
    return {"xs": [rng.int(-10000, 10000) for _ in range(N)], "ys": [rng.int(-10000, 10000) for _ in range(N)], "num_people": [rng.int(1, 100) for _ in range(N)]}


def spread_line(rng):
    # xs climbs from -10000 to 10000 in order, so no position is special.
    xs = [-10000 + (i * 20000) // (N - 1) for i in range(N)]
    ys = [rng.int(-10000, 10000) for _ in range(N)]
    num_people = [rng.int(1, 100) for _ in range(N)]
    return {"xs": xs, "ys": ys, "num_people": num_people}


def heavy_corners(rng):
    # Points alternate between two far corners, every weight at the limit.
    xs = [10_000 if i % 3 else -10_000 for i in range(N)]
    ys = [-10_000 if i % 3 else 10_000 for i in range(N)]
    return {"xs": xs, "ys": ys, "num_people": [100] * N}
