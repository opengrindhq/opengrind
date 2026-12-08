N = 100_000


def random_tree(rng):
    # Each node after the first hangs under a random earlier node, so the shape is random.
    parent = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    value = [rng.int(0, 1000000000) for _ in range(N)]
    return {'parent': parent, 'value': value}


def chain_tree(rng):
    # One long path from the root: every node has exactly one child.
    parent = [-1] + list(range(N - 1))
    value = [rng.int(0, 1000000000) for _ in range(N)]
    return {'parent': parent, 'value': value}


def full_star(rng):
    # Every node hangs directly under the root, and every value sits at the limit.
    parent = [-1] + [0] * (N - 1)
    value = [1000000000] * N
    return {'parent': parent, 'value': value}
