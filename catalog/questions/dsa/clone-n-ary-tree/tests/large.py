"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _nodes(parent, vals):
    # Node i is the child of parent[i]; position 0 is the root.
    kids = [[] for _ in vals]
    for i in range(1, len(vals)):
        kids[parent[i]].append(i)
    return [[vals[i], kids[i]] for i in range(len(vals))]


def random_tree(rng):
    # Each new node hangs off a random earlier node: bushy, and only a few dozen levels deep.
    parent = [0] + [rng.int(0, i - 1) for i in range(1, N)]
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"root": _nodes(parent, vals)}


def deep_spine(rng):
    # A spine of 1,000 nodes, each the child of the one before. The rest are leaves hung off the spine
    # above its last node, so no path has more than 1,000 nodes.
    parent = [0] + [i - 1 if i < 1000 else rng.int(0, 998) for i in range(1, N)]
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"root": _nodes(parent, vals)}


def wide_root(rng):
    # One root with every other node as its child.
    parent = [0] * N
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    return {"root": _nodes(parent, vals)}
