"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def twelve_random_coins(rng):
    return {"coins": rng.sample(range(2, 1000), 12), "amount": 10000}


def unreachable_odd_amount(rng):
    return {"coins": [2 * value for value in rng.sample(range(1, 500), 12)], "amount": 9999}


def deep_and_overflow(rng):
    coins = [1, 2500, 3334, 5001, 2147483647]
    rng.shuffle(coins)
    return {"coins": coins, "amount": 10000}
