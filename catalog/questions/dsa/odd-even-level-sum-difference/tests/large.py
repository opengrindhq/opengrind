# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 100_000


def random_tree(rng):
    # About a quarter of the entries are missing children.
    values = []
    for _ in range(N):
        if rng.int(0, 3) == 0:
            values.append(-1)
        else:
            values.append(rng.int(0, 10_000))
    return {'values': values}


def sparse_tree(rng):
    # Most entries are missing children, but the root is real.
    values = [rng.int(0, 10_000)]
    for _ in range(N - 1):
        if rng.int(0, 9) < 7:
            values.append(-1)
        else:
            values.append(rng.int(0, 10_000))
    return {'values': values}


def deep_chain(rng):
    # Each node has a real left child and a missing right child, so the tree is one long chain.
    values = [rng.int(0, 10_000)]
    for _ in range((N - 1) // 2):
        values.append(rng.int(0, 10_000))
        values.append(-1)
    return {'values': values}


def full_max(rng):
    # Every entry at the limit: the largest possible sums.
    return {'values': [10_000] * N}
