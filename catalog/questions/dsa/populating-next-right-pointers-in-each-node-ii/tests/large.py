"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_NODES = 6000


def _random_tree(rng, nodes, percent):
    # Level order with gaps: every node that exists gets two child slots, each filled with a node with the
    # given chance until the node count is reached. Gaps under missing nodes are not written, and trailing
    # gaps are dropped, as the format allows.
    out = [rng.int(-100, 100)]
    made = 1
    i = 0
    while i < len(out):
        if out[i] is not None:
            for _ in range(2):
                if made < nodes and rng.int(1, 100) <= percent:
                    out.append(rng.int(-100, 100))
                    made += 1
                else:
                    out.append(None)
        i += 1
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    return {"root": _random_tree(rng, MAX_NODES, 75)}


def skinny_tree(rng):
    # A spine of 3,000 nodes, each the left child of the one above, so the tree is 3,000 deep. The other
    # 3,000 leaves each hang off a spine node as its right child, so every spine node gets exactly one and
    # each depth holds two nodes. It stresses depth, not width.
    total, spine = MAX_NODES, MAX_NODES // 2
    values = [rng.int(-100, 100) for _ in range(total)]
    left = [None] * total
    right = [None] * total
    for i in range(spine - 1):
        left[i] = i + 1
    for k in range(spine, total):
        i = rng.int(0, spine - 1)
        while right[i] is not None:
            i = (i + 1) % spine
        right[i] = k
    out = [values[0]]
    queue = [0]
    pos = 0
    while pos < len(queue):
        node = queue[pos]
        pos += 1
        for child in (left[node], right[node]):
            if child is None:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def wide_tree(rng):
    # Filled level by level with 90% of child slots used, so the last levels are wide.
    return {"root": _random_tree(rng, MAX_NODES, 90)}
