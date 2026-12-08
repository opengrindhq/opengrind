"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
MAX = 1_000_000_000


def random_intervals(rng):
    out = []
    for _ in range(N):
        start = rng.int(0, MAX - 1)
        length = rng.int(1, 1_000_000)
        end = min(start + length, MAX)
        out.append([start, end])
    return {"intervals": out}


def disjoint_days(rng):
    out = []
    for i in range(N):
        start = i * 10_000
        out.append([start, start + rng.int(1, 9_999)])
    rng.shuffle(out)
    return {"intervals": out}


def dense_days(rng):
    out = []
    for _ in range(N):
        start = rng.int(0, 5_000)
        out.append([start, start + rng.int(1, 3_000)])
    return {"intervals": out}
