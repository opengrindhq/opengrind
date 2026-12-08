N = 100000


def stock_random(rng):
    items = ['s' + str(i) for i in range(N)]
    counts = [rng.int(0, 2) for _ in range(N)]
    requests = ['s' + str(rng.int(0, N + 999)) for _ in range(N)]
    return {'items': items, 'counts': counts, 'requests': requests}


def stock_hits(rng):
    items = ['s' + str(i) for i in range(N)]
    counts = [1000000000] * N
    requests = ['s' + str(rng.int(0, N - 1)) for _ in range(N)]
    return {'items': items, 'counts': counts, 'requests': requests}


def stock_missing(rng):
    items = ['s' + str(i) for i in range(N)]
    counts = [rng.int(0, 10000) for _ in range(N)]
    requests = ['x' + str(rng.int(0, N)) for _ in range(N)]
    return {'items': items, 'counts': counts, 'requests': requests}
