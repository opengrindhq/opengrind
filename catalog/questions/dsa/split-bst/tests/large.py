"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50


def _insert(root, v):
    # A node is [value, left, right]. Insert keeps the search order.
    node = [v, None, None]
    if root is None:
        return node
    cur = root
    while True:
        side = 1 if v < cur[0] else 2
        if cur[side] is None:
            cur[side] = node
            return root
        cur = cur[side]


def _level_order(root):
    # Level order, with null for each missing child of a node that exists.
    out, queue, head = [root[0]], [root], 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (node[1], node[2]):
            if child is None:
                out.append(None)
            else:
                out.append(child[0])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def random_bst(rng):
    # Values arrive in random order, so the shape is random too.
    root = None
    for v in rng.sample(range(0, 1001), N):
        root = _insert(root, v)
    return {"root": _level_order(root), "target": rng.int(0, 1000)}


def chain_50(rng):
    # Ascending values in a chain that leans right, split at one of the values in it.
    vals = sorted(rng.sample(range(0, 1001), N))
    out = []
    for i, v in enumerate(vals):
        out.append(v)
        if i < N - 1:
            out.append(None)
    return {"root": out, "target": vals[rng.int(0, N - 1)]}
