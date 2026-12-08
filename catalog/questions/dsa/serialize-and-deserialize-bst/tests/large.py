"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree argument is its level order, with None for each missing child, and no trailing None."""

N = 10_000


def _round_trip(tree):
    # A class question: serialize the tree with one Codec, then deserialize the result with a second one.
    return {"calls": ["Codec", "serialize", "Codec", "deserialize"],
            "inputs": [[], [tree], [], [{"from": 1}]]}


def _level_order(root):
    out, queue, i = [], [root], 0
    while i < len(queue):
        node = queue[i]
        i += 1
        if node is None:
            out.append(None)
            continue
        out.append(node[0])
        queue.append(node[1])
        queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def _insert(root, v):
    # A node is [value, left, right]. The values are distinct, so there are no ties to place.
    if root is None:
        return [v, None, None]
    node = root
    while True:
        side = 1 if v < node[0] else 2
        if node[side] is None:
            node[side] = [v, None, None]
            return root
        node = node[side]


def random_bst(rng):
    # Distinct values, added in random order: a bushy tree a few dozen levels deep.
    pool = rng.sample(range(0, 10_001), N)
    root = None
    for v in pool:
        root = _insert(root, v)
    return _round_trip(_level_order(root))


def sorted_chain(rng):
    # Values in increasing order: every node is the right child of the one before.
    vals = sorted(rng.sample(range(0, 10_001), N))
    out = []
    for v in vals:
        out.append(v)
        out.append(None)
    out.pop()
    return _round_trip(out)


def descending_chain(rng):
    # Values in decreasing order: every node is the left child of the one before.
    vals = sorted(rng.sample(range(0, 10_001), N), reverse=True)
    out = [vals[0]]
    for v in vals[1:]:
        out.append(v)
        out.append(None)
    out.pop()
    return _round_trip(out)
