"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are level order, with null for a missing child. Expected outputs are computed by
the build, never written here."""


def zero_chain(rng):
    # A single lean chain of 5,000 nodes, every value zero: one path, as long as the tree is deep.
    return {"root": [0] + [0, None] * 4999, "target_sum": 0}


def caterpillar(rng):
    # A spine of 2,500 nodes. Each spine node also has a leaf on its left, so there are 2,500 leaves,
    # and the leaves sit deep down. Walking up from each leaf is slow here.
    root = [rng.int(-1000, 1000)]
    for i in range(2500):
        leaf = rng.int(-1000, 1000)
        spine = rng.int(-1000, 1000) if i < 2499 else None
        root += [leaf, spine, None, None]
    return {"root": root, "target_sum": rng.int(-1000, 1000)}


def random_tree(rng):
    # Up to 5,000 nodes; each node has a left and a right child with a fixed chance.
    root = [rng.int(-1000, 1000)]
    nodes = 1
    s = 0
    while s < len(root):
        if root[s] is None:
            s += 1
            continue
        left = None
        right = None
        if nodes < 5000 and rng.int(0, 9) < 6:
            left = rng.int(-1000, 1000)
            nodes += 1
        if nodes < 5000 and rng.int(0, 9) < 6:
            right = rng.int(-1000, 1000)
            nodes += 1
        root += [left, right]
        s += 1
    return {"root": root, "target_sum": rng.int(-1000, 1000)}
