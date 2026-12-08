"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500
M = 500


def _queries(rng, n, m, lo_span, hi_span):
    # Each query is a range of length between lo_span and hi_span, with l < r.
    l, r = [], []
    for _ in range(m):
        width = rng.int(lo_span, hi_span)
        a = rng.int(0, n - 1 - width)
        l.append(a)
        r.append(a + width)
    return l, r


def random_values(rng):
    nums = [rng.int(-100_000, 100_000) for _ in range(N)]
    l, r = _queries(rng, N, M, 1, N - 1)
    return {"nums": nums, "l": l, "r": r}


def progressions(rng):
    # A progression in order, so most ranges pass, with a tenth of the values replaced.
    base = rng.int(-50_000, 0)
    step = rng.int(1, 200)
    nums = [base + step * k for k in range(N)]
    for _ in range(N // 10):
        nums[rng.int(0, N - 1)] = rng.int(-100_000, 100_000)
    l, r = _queries(rng, N, M, 1, 40)
    return {"nums": nums, "l": l, "r": r}


def small_values(rng):
    nums = [rng.int(-20, 20) for _ in range(N)]
    l, r = _queries(rng, N, M, 1, 5)
    return {"nums": nums, "l": l, "r": r}
