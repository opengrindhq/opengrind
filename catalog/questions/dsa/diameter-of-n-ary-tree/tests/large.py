"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the argument by name.
The expected outputs are computed by the build, never written here."""


def _tree(values, parents):
    # Node i (position i) is a child of parents[i - 1]; position 0 is the root.
    children = [[] for _ in values]
    for child, parent in enumerate(parents, 1):
        children[parent].append(child)
    return [[values[i], children[i]] for i in range(len(values))]


def random_tree(rng):
    n = 10000
    values = [rng.int(-10000, 10000) for _ in range(n)]
    parents = [rng.int(0, i - 1) for i in range(1, n)]
    return {"root": _tree(values, parents)}


def deep_chain(rng):
    # The first 1000 nodes form a line. The rest hang below the first 999, so no path is longer than 1000 nodes.
    n = 10000
    values = [rng.int(-10000, 10000) for _ in range(n)]
    parents = [i - 1 for i in range(1, 1000)] + [rng.int(0, 998) for _ in range(1000, n)]
    return {"root": _tree(values, parents)}


def star(rng):
    n = 10000
    values = [7] * n
    parents = [0] * (n - 1)
    return {"root": _tree(values, parents)}


def ternary(rng):
    n = 10000
    values = [rng.int(-10000, 10000) for _ in range(n)]
    parents = [(i - 1) // 3 for i in range(1, n)]
    return {"root": _tree(values, parents)}
