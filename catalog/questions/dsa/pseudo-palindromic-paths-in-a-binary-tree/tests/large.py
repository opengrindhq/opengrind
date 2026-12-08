"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here. Trees are given in
level order, with null for a missing child."""


def chain_long(rng):
    # A tree where every node has only a left child: 100,000 nodes in one line.
    vals = [rng.int(1, 9) for _ in range(100000)]
    out = [vals[0]]
    for v in vals[1:]:
        out += [v, None]
    out.pop()  # the trailing null is not needed
    return {"root": out}


def caterpillar_long(rng):
    # A spine where each node has a leaf on its right. Every leaf sits at a different depth.
    m = 50000
    spine = [rng.int(1, 9) for _ in range(m)]
    leaf = [rng.int(1, 9) for _ in range(m)]
    out = [spine[0], spine[1], leaf[0]]
    for k in range(2, m):
        out += [spine[k], leaf[k - 1], None, None]
    while out[-1] is None:
        out.pop()
    return {"root": out}


def balanced_long(rng):
    # A complete tree, so the level order has no gaps.
    return {"root": [rng.int(1, 9) for _ in range(100000)]}
