"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by parameter name. Expected outputs are computed by the build, never written here."""


def random_basket(rng):
    n = 6
    price = [rng.int(1, 10) for _ in range(n)]
    needs = [rng.int(0, 10) for _ in range(n)]
    special = []
    for k in range(100):
        counts = [0] * n
        if k < 8:
            for _ in range(rng.int(1, 3)):
                counts[rng.int(0, n - 1)] += rng.int(1, 3)
            cost = rng.int(1, 40)
        else:
            counts[rng.int(0, n - 1)] = rng.int(11, 50)
            cost = rng.int(1, 50)
        special.append(counts + [cost])
    return {"price": price, "special": special, "needs": needs}


def deep_basket(rng):
    n = 6
    price = [rng.int(5, 10) for _ in range(n)]
    needs = [10] * n
    special = []
    for k in range(100):
        counts = [0] * n
        if k < 6:
            for _ in range(rng.int(1, 3)):
                counts[rng.int(0, n - 1)] += rng.int(1, 2)
            cost = rng.int(1, 30)
        else:
            counts[rng.int(0, n - 1)] = rng.int(11, 50)
            cost = rng.int(1, 30)
        special.append(counts + [cost])
    return {"price": price, "special": special, "needs": needs}


def sparse_offers(rng):
    n = 6
    price = [rng.int(1, 10) for _ in range(n)]
    needs = [rng.int(0, 10) for _ in range(n)]
    special = []
    for _ in range(100):
        a, b = rng.int(0, n - 1), rng.int(0, n - 1)
        counts = [0] * n
        counts[a] += rng.int(1, 3)
        counts[b] += rng.int(1, 3)
        special.append(counts + [rng.int(20, 50)])
    return {"price": price, "special": special, "needs": needs}
