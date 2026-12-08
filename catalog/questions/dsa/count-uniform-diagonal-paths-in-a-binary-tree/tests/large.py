N = 100_000


def random_heap(rng):
    # Complete tree in level order with small values, so many diagonals match by chance.
    return {'root': [rng.int(1, 3) for _ in range(N)]}


def right_spine(rng):
    # A straight right-leaning chain of 100,000 nodes at the top value; the None entries are missing left children.
    root = []
    for _ in range(N - 1):
        root.append(10_000)
        root.append(None)
    root.append(10_000)
    return {'root': root}


def full_heap_max(rng):
    # A complete tree where every node holds the largest value.
    return {'root': [10_000] * N}
