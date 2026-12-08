N = 100_000


def random_functional(rng):
    target = [rng.int(0, N - 1) for _ in range(N)]
    weight = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"target": target, "weight": weight}


def one_big_cycle(rng):
    order = list(range(N))
    rng.shuffle(order)
    target = [0] * N
    for i in range(N):
        target[order[i]] = order[(i + 1) % N]
    return {"target": target, "weight": [10_000] * N}


def long_tail(rng):
    # A path of N-1 nodes leads into a two-node cycle at the far end.
    target = [i + 1 for i in range(N - 1)] + [N - 2]
    weight = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"target": target, "weight": weight}
