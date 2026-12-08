"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_spans(rng):
    # Long spans with random ends across the whole range: most balloons share a few arrows.
    points = []
    for _ in range(N):
        start = rng.int(-2147483648, 2147483646)
        points.append([start, rng.int(start + 1, 2147483647)])
    return {"points": points}


def short_spans(rng):
    # Short spans scattered across the whole range: most of them need an arrow of their own.
    points = []
    for _ in range(N):
        start = rng.int(-2147483648, 2147483600)
        points.append([start, start + rng.int(1, 40)])
    return {"points": points}


def chain_shuffled(rng):
    # Each span overlaps its neighbours in one long chain, and the list is shuffled.
    points = [[i * 20000, i * 20000 + 40000] for i in range(N)]
    rng.shuffle(points)
    return {"points": points}
