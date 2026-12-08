"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
MAX = 100_000


def _spaced(rng):
    # 10,000 intervals built from 20,000 different values, so no two intervals overlap or touch.
    points = sorted(rng.sample(list(range(0, MAX + 1)), 2 * N))
    return [[points[2 * k], points[2 * k + 1]] for k in range(N)]


def random_insert(rng):
    intervals = _spaced(rng)
    a = rng.int(0, MAX - 50)
    return {"intervals": intervals, "new_interval": [a, a + rng.int(0, 50)]}


def swallow_all(rng):
    return {"intervals": _spaced(rng), "new_interval": [0, MAX]}


def touch_middle(rng):
    # Starts where one interval ends and ends where another starts: all three in the middle merge into one.
    intervals = _spaced(rng)
    return {"intervals": intervals, "new_interval": [intervals[4999][1], intervals[5001][0]]}
