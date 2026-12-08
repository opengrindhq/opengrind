"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _check_every_count_fits(amount, coins):
    # Every intermediate count any correct method computes is at most ways(j) with all the
    # coins for some j <= amount. Keep them all below 2^31 so 32-bit tables are safe.
    ways = [0] * (amount + 1)
    ways[0] = 1
    for coin in coins:
        for a in range(coin, amount + 1):
            ways[a] += ways[a - coin]
    if max(ways) >= 2 ** 31:
        raise ValueError("a count overflows 32 bits; change the recipe")


def three_hundred_coins(rng):
    small = [7, 11, 13]
    pool = [v for v in range(600, 5001) if v not in small]
    # Largest first: in a shuffled order a memo that loops over every later coin in each
    # state lands right at the time limit, and a test that passes or fails by luck is unfair.
    coins = sorted(small + rng.sample(pool, 297), reverse=True)
    _check_every_count_fits(5000, coins)
    return {"amount": 5000, "coins": coins}


def near_int_limit(rng):
    coins = [647, 4, 1, 3, 2]
    _check_every_count_fits(5000, coins)
    return {"amount": 5000, "coins": coins}


def odd_amount_even_coins(rng):
    coins = [2, 4, 6, 8] + rng.sample(range(2500, 5001, 2), 296)
    rng.shuffle(coins)
    _check_every_count_fits(4999, coins)
    return {"amount": 4999, "coins": coins}
