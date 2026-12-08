def random_deep(rng):
    n = rng.int(40, 50)
    return {"n": n, "k": rng.int(1, 2 ** (n - 1))}


def last_positions(rng):
    # The last few nodes on the deepest level, where k is at the limit.
    return {"n": 50, "k": 2 ** 49 - rng.int(0, 1000)}
