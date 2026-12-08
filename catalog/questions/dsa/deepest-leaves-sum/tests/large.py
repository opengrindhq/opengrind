"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Trees are level-order lists with None for a missing child, as the statement's format describes: the children of
each present node are read in order, two entries per present node. Trailing Nones are dropped."""


def _random_tree(rng, n, left_pct, right_pct):
    arr = [rng.int(1, 100)]
    nodes = 1
    placed = 1
    p = 0
    while placed < n and p < nodes:
        p += 1
        added = 0
        for chance in (left_pct, right_pct):
            if placed < n and rng.int(1, 100) <= chance:
                arr.append(rng.int(1, 100))
                nodes += 1
                placed += 1
                added += 1
            else:
                arr.append(None)
        if added == 0 and p == nodes and placed < n:
            # The last open node got no child: give it one so the tree reaches n nodes.
            arr[-2] = rng.int(1, 100)
            nodes += 1
            placed += 1
    while arr and arr[-1] is None:
        arr.pop()
    return arr


def random_small(rng):
    return {"root": _random_tree(rng, 20, 60, 60)}


def random_big(rng):
    return {"root": _random_tree(rng, 10000, 55, 45)}


def zigzag_chain(rng):
    # Every node has one child, alternating left and right: 10,000 levels deep.
    vals = [rng.int(1, 100) for _ in range(10000)]
    arr = [vals[0]]
    for k in range(9999):
        if k % 2 == 0:
            arr += [vals[k + 1], None]
        else:
            arr += [None, vals[k + 1]]
    while arr and arr[-1] is None:
        arr.pop()
    return {"root": arr}


def complete_tree(rng):
    # A full tree of 10,000 nodes, listed level by level with no gaps.
    return {"root": [rng.int(1, 100) for _ in range(10000)]}
