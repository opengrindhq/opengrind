# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def random_row(rng):
    caps = [rng.int(1, 10**9) for _ in range(100000)]
    thresholds = [rng.int(0, c - 1) for c in caps]
    return {"capacities": caps, "thresholds": thresholds}


def max_row(rng):
    caps = [10**9] * 100000
    thresholds = [rng.int(0, 10**9 - 1) for _ in range(100000)]
    return {"capacities": caps, "thresholds": thresholds}


def spread_row(rng):
    pairs = [(s, rng.int(0, s - 1)) for s in range(1, 100001)]
    rng.shuffle(pairs)
    return {"capacities": [p[0] for p in pairs], "thresholds": [p[1] for p in pairs]}
