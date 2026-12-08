# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 2000


def random_row(rng):
    order = list(range(1, N + 1))
    rng.shuffle(order)
    return {'order': order, 'window': rng.int(2, N - 1)}


def descending_row(rng):
    # The whole row is the reverse of sorted, so every block needs sorting.
    return {'order': list(range(N, 0, -1)), 'window': 1500}


def zigzag_row(rng):
    # Alternates a high value and a low value.
    high = list(range(N, N // 2, -1))
    low = list(range(1, N // 2 + 1))
    order = []
    for i in range(N // 2):
        order.append(high[i])
        order.append(low[i])
    return {'order': order, 'window': rng.int(2, 1000)}
