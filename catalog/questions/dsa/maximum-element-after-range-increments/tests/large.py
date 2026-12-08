# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_ops(rng):
    ops = []
    for _ in range(N):
        left = rng.int(1, N)
        right = rng.int(left, N)
        ops.append([left, right])
    return {'n': N, 'operations': ops}


def full_ops(rng):
    # Every operation covers the whole array, so the largest value is the number of operations.
    return {'n': N, 'operations': [[1, N] for _ in range(N)]}


def repeated_point(rng):
    p = rng.int(1, N)
    return {'n': N, 'operations': [[p, p] for _ in range(N)]}
