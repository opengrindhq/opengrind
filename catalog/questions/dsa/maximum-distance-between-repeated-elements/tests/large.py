# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_spread(rng):
    return {"nums": [rng.int(-10000, 10000) for _ in range(100000)]}


def paired_shuffle(rng):
    # Each value from -10000 to 9999 appears five times, shuffled, so the gaps are spread out.
    base = list(range(-10000, 10000)) * 5
    rng.shuffle(base)
    return {"nums": base}


def all_equal_max(rng):
    # Every entry at the largest allowed value.
    return {"nums": [10000] * 100000}
