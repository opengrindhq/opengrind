"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""


def _tree(rng, n, parent_of, hi):
    # parent_of(v) gives the parent of node v (v >= 1) before the labels are shuffled.
    labels = list(range(n))
    rng.shuffle(labels)
    edges = [[labels[parent_of(v)], labels[v]] for v in range(1, n)]
    rng.shuffle(edges)
    nums = [rng.int(1, hi) for _ in range(n)]
    return {"nums": nums, "edges": edges}


def random_small(rng):
    return _tree(rng, 8, lambda v: rng.int(0, v - 1), 100)


def random_medium(rng):
    return _tree(rng, 50, lambda v: rng.int(0, v - 1), 100)


def random_tree(rng):
    return _tree(rng, 1000, lambda v: rng.int(0, v - 1), 100_000_000)


def path_tree(rng):
    return _tree(rng, 1000, lambda v: v - 1, 100_000_000)


def binary_tree(rng):
    return _tree(rng, 1000, lambda v: (v - 1) // 2, 100_000_000)
