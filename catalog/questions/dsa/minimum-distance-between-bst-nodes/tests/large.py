"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _tree_from(values):
    # Insert the values in the order given, then write the tree level by level with None for gaps.
    root = None
    for v in values:
        if root is None:
            root = [v, None, None]
            continue
        node = root
        while True:
            side = 1 if v < node[0] else 2
            if node[side] is None:
                node[side] = [v, None, None]
                break
            node = node[side]
    out = []
    queue = [root]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        if node is None:
            out.append(None)
        else:
            out.append(node[0])
            queue.append(node[1])
            queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def random_bst(rng):
    # 100 distinct values inserted in random order: a fairly bushy tree.
    values = rng.sample(list(range(0, 100_001)), 100)
    return {"root": _tree_from(values)}


def chain_bst(rng):
    # Sorted values inserted in order: every node is a right child, so the tree is a long chain.
    values = sorted(rng.sample(list(range(0, 100_001)), 100))
    return {"root": _tree_from(values)}


def top_range_bst(rng):
    # 100 values packed at the top of the allowed range.
    values = rng.sample(list(range(99_901, 100_001)), 100)
    return {"root": _tree_from(values)}
