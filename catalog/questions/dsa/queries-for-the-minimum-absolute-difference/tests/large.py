"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
QUERIES = 20_000


def _windows(rng, n, count):
    out = []
    for _ in range(count):
        l = rng.int(0, n - 2)
        out.append([l, rng.int(l + 1, n - 1)])
    return out


def random_queries(rng):
    return {"nums": [rng.int(1, 100) for _ in range(N)], "queries": _windows(rng, N, QUERIES)}


def mostly_one_value(rng):
    # Nearly every entry is 42, so a window only has a gap when it reaches one of the few other entries.
    nums = [42] * N
    for i in rng.sample(range(N), 40):
        nums[i] = rng.int(1, 100)
    return {"nums": nums, "queries": _windows(rng, N, QUERIES)}


def alternating_extremes(rng):
    nums = [1 if i % 2 == 0 else 100 for i in range(N)]
    return {"nums": nums, "queries": _windows(rng, N, QUERIES)}
