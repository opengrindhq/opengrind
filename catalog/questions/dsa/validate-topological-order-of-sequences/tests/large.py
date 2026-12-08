N = 100_000


def random_valid(rng):
    # A hidden random order, with dependencies drawn only from pairs that follow it.
    perm = list(range(N))
    rng.shuffle(perm)
    edges = []
    for _ in range(100_000):
        i = rng.int(0, N - 2)
        j = rng.int(i + 1, N - 1)
        edges.append([perm[i], perm[j]])
    other = list(range(N))
    rng.shuffle(other)
    return {"n": N, "edges": edges, "orders": [perm, other]}


def chain_swapped(rng):
    # A long chain of dependencies; the second sequence swaps two neighbours in the middle.
    labels = list(range(N))
    rng.shuffle(labels)
    edges = [[labels[i], labels[i + 1]] for i in range(N - 1)]
    good = labels[:]
    bad = labels[:]
    mid = N // 2
    bad[mid], bad[mid + 1] = bad[mid + 1], bad[mid]
    return {"n": N, "edges": edges, "orders": [good, bad]}


def many_orders(rng):
    # No dependencies: every full permutation is valid, and a sequence one item short is not.
    orders = []
    for _ in range(3):
        seq = list(range(N))
        rng.shuffle(seq)
        orders.append(seq)
    short = list(range(N - 1))
    rng.shuffle(short)
    orders.append(short)
    return {"n": N, "edges": [], "orders": orders}
