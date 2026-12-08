# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_forest(rng):
    # Each node either starts a new tree or hangs under an earlier node, so there are no loops.
    parent = [-1]
    for i in range(1, N):
        if rng.int(0, 999) == 0:
            parent.append(-1)
        else:
            parent.append(rng.int(0, i - 1))
    return {"parent": parent}


def deep_chain(rng):
    # One path: node i hangs under node i - 1, so every walk up to the root is long.
    return {"parent": [-1] + [i - 1 for i in range(1, N)]}


def many_roots(rng):
    # Every node is its own tree: all sizes tie, so the answer is the smallest root.
    return {"parent": [-1] * N}
