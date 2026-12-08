"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50000


def small_random(rng):
    # Costs come in pairs, so the counts are even; about one case in four gets an odd cost and answers -1.
    n = rng.int(1, 4)
    pool = [rng.int(1, 9) for _ in range(n)] * 2
    rng.shuffle(pool)
    basket1, basket2 = pool[:n], pool[n:]
    if rng.int(0, 3) == 0:
        basket2[0] = 10
    return {"basket1": basket1, "basket2": basket2}


def paired_pool(rng):
    # Every cost appears twice in total, both copies in one basket, so every cost has to move.
    # Costs sit high in the range, so the cheap route costs about 10^9 and the sum passes 32 bits.
    values = rng.sample(range(500000000, 1000000001), N)
    basket1, basket2 = [], []
    for index, cost in enumerate(values):
        if index < N // 2:
            basket1 += [cost, cost]
        else:
            basket2 += [cost, cost]
    rng.shuffle(basket1)
    rng.shuffle(basket2)
    return {"basket1": basket1, "basket2": basket2}


def long_equal(rng):
    basket1 = [rng.int(1, 10**9) for _ in range(N)]
    basket2 = list(basket1)
    rng.shuffle(basket2)
    return {"basket1": basket1, "basket2": basket2}


def long_odd(rng):
    # The same fruit in both baskets, except one cost in basket 2 changed: some cost now has an odd count.
    basket1 = [rng.int(1, 10**9) for _ in range(N)]
    basket2 = list(basket1)
    rng.shuffle(basket2)
    basket2[0] = basket2[0] % 10**9 + 1
    return {"basket1": basket1, "basket2": basket2}
