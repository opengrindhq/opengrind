"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10**8


def random_intervals(rng):
    # 3000 intervals with random ends anywhere in the range.
    out = []
    for _ in range(3000):
        start = rng.int(0, LIMIT - 1)
        out.append([start, rng.int(start + 1, LIMIT)])
    return {"intervals": out}


def long_chain(rng):
    # 3000 intervals in a row, each one overlapping the next, so no single pair of numbers serves them all.
    step = rng.int(1000, 30000)
    length = rng.int(step + 1, 3 * step)
    return {"intervals": [[i * step, i * step + length] for i in range(3000)]}


def nested(rng):
    # 3000 intervals around one middle point, each a little wider than the one before.
    mid = rng.int(40_000_000, 60_000_000)
    return {"intervals": [[mid - k, mid + k + 1] for k in range(1, 3001)]}
