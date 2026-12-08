N = 100_000
Q = 100_000


def random_tree(rng):
    # Each node hangs below a random earlier node, so the tree is bushy and shallow.
    parent = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    labels = [rng.int(0, 50_000) for _ in range(N)]
    queries = [rng.int(0, N - 1) for _ in range(Q)]
    return dict(parent=parent, labels=labels, queries=queries)


def chain_tree(rng):
    # One long path: every query's subtree is most of the rest of the path.
    parent = [-1] + list(range(N - 1))
    labels = [rng.int(0, 1_000_000_000) for _ in range(N)]
    queries = [rng.int(0, N - 1) for _ in range(Q)]
    return dict(parent=parent, labels=labels, queries=queries)


def star_tree(rng):
    # Every node hangs directly under the root; the small label range makes repeats common.
    parent = [-1] + [0] * (N - 1)
    labels = [rng.int(0, 99) for _ in range(N)]
    queries = [rng.int(0, N - 1) for _ in range(Q)]
    return dict(parent=parent, labels=labels, queries=queries)
