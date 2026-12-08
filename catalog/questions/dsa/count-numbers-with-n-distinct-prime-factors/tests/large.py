# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

Q = 10000


def wide_ranges(rng):
    # Long ranges with random counts, so almost every query has many numbers to check.
    lows = [rng.int(1, 100) for _ in range(Q)]
    highs = [rng.int(9900, 10000) for _ in range(Q)]
    counts = [rng.int(1, 5) for _ in range(Q)]
    return {"lows": lows, "highs": highs, "counts": counts}


def random_queries(rng):
    # Any valid range, with N anywhere from 1 to 10.
    lows, highs, counts = [], [], []
    for _ in range(Q):
        a = rng.int(1, 10000)
        b = rng.int(a, 10000)
        lows.append(a)
        highs.append(b)
        counts.append(rng.int(1, 10))
    return {"lows": lows, "highs": highs, "counts": counts}
