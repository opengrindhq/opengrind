"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_coins(rng):
    coins = rng.sample(list(range(1, 1001)), 100)
    return {"coins": coins, "target": 1000, "gap": rng.int(2, 30)}


def dense_coins(rng):
    return {"coins": list(range(1, 101)), "target": 1000, "gap": 1}


def spread_coins(rng):
    coins = [10 * k for k in range(1, 101)]
    rng.shuffle(coins)
    return {"coins": coins, "target": 1000, "gap": 10}
