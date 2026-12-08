"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100


def random_cloud(rng):
    xs = [rng.int(-10000, 10000) for _ in range(N)]
    ys = [rng.int(-10000, 10000) for _ in range(N)]
    return {"xs": xs, "ys": ys, "perimeter": rng.int(1, 10000)}


def dense_square(rng):
    xs = [rng.int(0, 15) for _ in range(N)]
    ys = [rng.int(0, 15) for _ in range(N)]
    return {"xs": xs, "ys": ys, "perimeter": rng.int(1, 30)}


def edge_limits(rng):
    xs = [-10000 if i % 2 == 0 else 10000 for i in range(N)]
    ys = [rng.int(-10000, 10000) for _ in range(N)]
    rng.shuffle(ys)
    return {"xs": xs, "ys": ys, "perimeter": 10000}
