N = 30000
Q = 30000
VALUES = [1, 2, 3, 4, 6, 8, 9, 12, 18, 30, 5, 10, 7, 14, 21, 49]


def random_row(rng):
    a = [rng.int(1, 10000) for _ in range(N)]
    left = []
    right = []
    for _ in range(Q):
        l = rng.int(0, N - 1)
        left.append(l)
        right.append(rng.int(l, N - 1))
    return {'a': a, 'left': left, 'right': right}


def smooth_row(rng):
    # Few distinct prime sets, so many positions pair up and the answers are large.
    a = [VALUES[rng.int(0, 15)] for _ in range(N)]
    left = []
    right = []
    for _ in range(Q):
        l = rng.int(0, N - 1)
        left.append(l)
        right.append(rng.int(l, N - 1))
    return {'a': a, 'left': left, 'right': right}


def full_row(rng):
    # Every value at the limit and one query over the whole row.
    a = [10000] * N
    left = [0]
    right = [N - 1]
    for _ in range(Q - 1):
        l = rng.int(0, N - 1)
        left.append(l)
        right.append(rng.int(l, N - 1))
    return {'a': a, 'left': left, 'right': right}
