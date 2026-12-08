"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_row(rng):
    intervals = []
    for _ in range(N):
        a, b = rng.int(0, 10_000), rng.int(0, 10_000)
        intervals.append([min(a, b), max(a, b)])
    return {"intervals": intervals}


def chain_shuffled(rng):
    # Each interval touches the next, so the whole list joins into [0, 10000].
    intervals = [[i, i + 1] for i in range(N)]
    rng.shuffle(intervals)
    return {"intervals": intervals}


def points_shuffled(rng):
    intervals = [[i, i] for i in range(N)]
    rng.shuffle(intervals)
    return {"intervals": intervals}
