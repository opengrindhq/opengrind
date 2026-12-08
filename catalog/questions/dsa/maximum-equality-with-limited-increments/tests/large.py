N = 100_000


def random_row(rng):
    return {"a": [rng.int(1, 1_000_000_000) for _ in range(N)], "x": rng.int(0, 2_000_000_000)}


def rising_row(rng):
    # Values climb steadily, so runs stay long and the budget decides where they stop.
    return {"a": [1 + i * 9999 for i in range(N)], "x": rng.int(0, 2_000_000_000)}


def full_row(rng):
    # Every element at the limit with no budget: the whole array already matches.
    return {"a": [1_000_000_000] * N, "x": 0}
