# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def max_random(rng):
    # Every dish is covered by a pair-sized order, then random ranges are added on top.
    orders = []
    for i in range(0, N, 2):
        orders.append([i, min(i + 1, N - 1), rng.int(0, 10_000)])
    while len(orders) < N:
        left = rng.int(0, N - 1)
        right = rng.int(left, min(N - 1, left + 2_000))
        orders.append([left, right, rng.int(0, 10_000)])
    rng.shuffle(orders)
    return {'n': N, 'orders': orders}


def wide_row(rng):
    # The last dish is served only by the whole-row order, so the answer is that order's price; the single-dish orders are decoys.
    orders = [[0, N - 1, rng.int(9_000, 10_000)]]
    for i in range(N - 1):
        orders.append([i, i, rng.int(0, 10_000)])
    rng.shuffle(orders)
    return {'n': N, 'orders': orders}


def full_row(rng):
    # Every dish has its own order at the top price: the largest possible answer.
    return {'n': N, 'orders': [[i, i, 10_000] for i in range(N)]}


def random_medium(rng):
    n = 1_000
    orders = [[i, i, rng.int(0, 10_000)] for i in range(n)]
    for _ in range(1_000):
        left = rng.int(0, n - 1)
        right = rng.int(left, min(n - 1, left + 300))
        orders.append([left, right, rng.int(0, 10_000)])
    rng.shuffle(orders)
    return {'n': n, 'orders': orders}
