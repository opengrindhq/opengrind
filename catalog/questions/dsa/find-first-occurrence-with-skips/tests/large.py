N = 100_000
TOP = 1_000_000_000


def random_walk(rng):
    k = rng.int(1, 1000)
    heights = [rng.int(1, TOP)]
    for _ in range(N - 1):
        v = heights[-1] + rng.int(-k, k)
        if v < 1:
            v = 1
        if v > TOP:
            v = TOP
        heights.append(v)
    h = heights[rng.int(0, N - 1)]
    return {'heights': heights, 'k': k, 'h': h}


def plateau(rng):
    return {'heights': [TOP] * N, 'k': TOP, 'h': 1}


def rising_by_one(rng):
    return {'heights': [i + 1 for i in range(N)], 'k': 1, 'h': N}
