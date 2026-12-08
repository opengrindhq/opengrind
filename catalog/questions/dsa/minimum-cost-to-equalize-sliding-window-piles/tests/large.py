# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 10_000


def random_piles(rng):
    return {"heights": [rng.int(1, 100_000) for _ in range(N)], "k": 5_000}


def rising_piles(rng):
    # Heights climb steadily, so every window is different and no shortcut skips the work.
    return {"heights": [i * 10 + 1 for i in range(N)], "k": 5_000}


def flat_piles(rng):
    # Every pile at the limit: the largest heights, with a window of 2,500.
    return {"heights": [100_000] * N, "k": 2_500}
