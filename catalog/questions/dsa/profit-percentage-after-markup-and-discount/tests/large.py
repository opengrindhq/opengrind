def random_cost(rng):
    return {"cost": rng.int(1, 10**9)}


def top_cost(rng):
    # The largest allowed cost.
    return {"cost": 10**9}


def odd_cost(rng):
    # Just under the largest cost, with a product that overflows 32-bit integers.
    return {"cost": 999999999}
