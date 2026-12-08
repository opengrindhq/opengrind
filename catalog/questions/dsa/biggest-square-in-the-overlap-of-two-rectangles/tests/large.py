"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 1000
LIMIT = 10_000_000


def random_boxes(rng):
    bottom_left, top_right = [], []
    for _ in range(N):
        a = rng.int(1, LIMIT - 1)
        b = rng.int(1, LIMIT - 1)
        bottom_left.append([a, b])
        top_right.append([rng.int(a + 1, LIMIT), rng.int(b + 1, LIMIT)])
    return {"bottom_left": bottom_left, "top_right": top_right}


def packed_boxes(rng):
    # Every rectangle covers the centre point, so the shared parts are large.
    centre = 5_000_000
    bottom_left, top_right = [], []
    for _ in range(N):
        bottom_left.append([rng.int(1, centre - 1), rng.int(1, centre - 1)])
        top_right.append([rng.int(centre + 1, LIMIT), rng.int(centre + 1, LIMIT)])
    return {"bottom_left": bottom_left, "top_right": top_right}


def disjoint_columns(rng):
    # Each rectangle sits in its own strip of width 10,000, so no two share any area.
    bottom_left, top_right = [], []
    for i in range(N):
        b = rng.int(1, LIMIT - 1)
        bottom_left.append([10_000 * i + 1, b])
        top_right.append([10_000 * i + 9_000, rng.int(b + 1, LIMIT)])
    return {"bottom_left": bottom_left, "top_right": top_right}
