"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _build(values):
    # Insert the values one by one into a search tree kept as index lists: vals[i], kids[i] = [left, right].
    vals, kids = [], []
    for v in values:
        vals.append(v)
        kids.append([-1, -1])
        if len(vals) == 1:
            continue
        i = 0
        while True:
            side = 0 if v < vals[i] else 1
            if kids[i][side] == -1:
                kids[i][side] = len(vals) - 1
                break
            i = kids[i][side]
    return vals, kids


def _level_order(vals, kids):
    # Each present node lists its two children, null when missing, level by level; trailing nulls are dropped.
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        for side in (0, 1):
            child = kids[i][side]
            if child == -1:
                out.append(None)
            else:
                out.append(vals[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def deep_chain(rng):
    # 10,000 nodes in a straight line down the right side, in order.
    n = 10_000
    values = [i * 1 for i in range(n)]
    root = []
    for v in values:
        root.append(v)
        root.append(None)
    root.pop()
    return {"root": root, "k": rng.int(1, n)}


def random_tree(rng):
    values = rng.sample(range(0, 10_001), 10_000)
    vals, kids = _build(values)
    return {"root": _level_order(vals, kids), "k": rng.int(1, 10_000)}


def random_small(rng):
    values = rng.sample(range(0, 10_001), 25)
    vals, kids = _build(values)
    return {"root": _level_order(vals, kids), "k": rng.int(1, 25)}
