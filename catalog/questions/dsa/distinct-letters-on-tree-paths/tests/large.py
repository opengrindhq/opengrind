N = 100_000


def random_max(rng):
    letters = ''.join([chr(97 + rng.int(0, 25)) for _ in range(N)])
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    ops = []
    for _ in range(N):
        if rng.int(0, 2) == 0:
            ops.append([1, rng.int(0, N - 1), rng.int(0, 25)])
        else:
            ops.append([2, rng.int(0, N - 1), rng.int(0, N - 1)])
    return {'n': N, 'letters': letters, 'edges': edges, 'ops': ops}


def line_max(rng):
    order = list(range(N))
    rng.shuffle(order)
    letters = ''.join([chr(97 + rng.int(0, 25)) for _ in range(N)])
    edges = [[order[i - 1], order[i]] for i in range(1, N)]
    ops = []
    for _ in range(N):
        if rng.int(0, 3) == 0:
            ops.append([1, rng.int(0, N - 1), rng.int(0, 25)])
        else:
            ops.append([2, rng.int(0, N - 1), rng.int(0, N - 1)])
    return {'n': N, 'letters': letters, 'edges': edges, 'ops': ops}


def star_max(rng):
    letters = ''.join([chr(97 + rng.int(0, 25)) for _ in range(N)])
    edges = [[0, i] for i in range(1, N)]
    ops = []
    for _ in range(N):
        if rng.int(0, 3) == 0:
            ops.append([1, rng.int(0, N - 1), rng.int(0, 25)])
        else:
            ops.append([2, rng.int(0, N - 1), rng.int(0, N - 1)])
    return {'n': N, 'letters': letters, 'edges': edges, 'ops': ops}
