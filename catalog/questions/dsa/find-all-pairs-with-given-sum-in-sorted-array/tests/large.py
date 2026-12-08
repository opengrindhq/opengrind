N = 100_000


def random_sorted(rng):
    values = [rng.int(-10_000, 10_000) for _ in range(N)]
    values.sort()
    return {"nums": values, "target": 19_999}


def negative_extremes(rng):
    # Values are packed near the lowest limit, so the only matching pairs use -10,000.
    values = [rng.int(-10_000, -5_000) for _ in range(N)]
    values.sort()
    return {"nums": values, "target": -20_000}
