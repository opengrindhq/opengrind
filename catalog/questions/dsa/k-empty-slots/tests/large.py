N = 100000


def random_perm(rng):
    bulbs = list(range(1, N + 1))
    rng.shuffle(bulbs)
    return {"bulbs": bulbs, "k": rng.int(0, 2000)}


def outside_in(rng):
    order = []
    lo, hi = 1, N
    while lo <= hi:
        order.append(lo)
        lo += 1
        if lo <= hi:
            order.append(hi)
            hi -= 1
    return {"bulbs": order, "k": 1000}


def reverse_row(rng):
    return {"bulbs": list(range(N, 0, -1)), "k": 0}
