N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-1000, 10_000) for _ in range(N)]}


def extreme_mix(rng):
    vals = [rng.int(-10 ** 9, -1) for _ in range(40_000)] + [rng.int(1, 10 ** 9) for _ in range(60_000)]
    rng.shuffle(vals)
    return {"nums": vals}


def mostly_negative_front(rng):
    negs = [-rng.int(1, 10 ** 9) for _ in range(50_000)]
    poss = [rng.int(5 * 10 ** 8, 10 ** 9) for _ in range(50_000)]
    return {"nums": negs + poss}
