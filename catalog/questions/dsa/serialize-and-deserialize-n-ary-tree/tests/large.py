"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
The expected outputs are computed by the build, never written here."""


def _round_trip(root):
    return {"calls": ["Codec", "serialize", "Codec", "deserialize"], "inputs": [[], [root], [], [{"from": 1}]]}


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
    return _round_trip(_tree(values, parents))


def deep_chain(rng):
    # The first 1000 nodes form a line. The rest hang below the first 999, so no path is longer than 1000 nodes.
    n = 10000
    values = [rng.int(-10000, 10000) for _ in range(n)]
    parents = [i - 1 for i in range(1, 1000)] + [rng.int(0, 998) for _ in range(1000, n)]
    return _round_trip(_tree(values, parents))


def wide_root(rng):
    n = 10000
    values = [10000] * n
    parents = [0] * (n - 1)
    return _round_trip(_tree(values, parents))
