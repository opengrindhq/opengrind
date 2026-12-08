N = 100_000


def random_big(rng):
    length = rng.int(50_000, N)
    return {"length": length, "values": rng.int(2, 10**9), "changes": rng.int(0, length - 1)}


def full_changes(rng):
    # Every later position changes, at the largest values: the product must be reduced as it goes.
    return {"length": N, "values": 10**9, "changes": N - 1}


def half_changes(rng):
    return {"length": N, "values": 7, "changes": 50_000}
