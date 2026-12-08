"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. A tree is written in level order: a missing child is null, and null children take a slot."""


def _serialize(root):
    # Node = [value, left, right].
    out, queue = [], [root]
    while queue:
        node = queue.pop(0)
        if node is None:
            out.append(None)
            continue
        out.append(node[0])
        queue.append(node[1])
        queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def random_forest(rng):
    # Up to 1,000 nodes with distinct values, most children present, no deeper than about 12 levels.
    values = list(range(1, 1001))
    rng.shuffle(values)
    root = [values[0], None, None]
    nodes = [root]
    frontier = [(root, 0)]
    while len(nodes) < 1000 and frontier:
        node, depth = frontier.pop(0)
        if depth >= 11:
            continue
        for side in (1, 2):
            if len(nodes) < 1000 and rng.int(1, 10) <= 9:
                child = [values[len(nodes)], None, None]
                node[side] = child
                nodes.append(child)
                frontier.append((child, depth + 1))
    return {"root": _serialize(root), "to_delete": rng.sample(range(1, 1001), rng.int(100, 400))}


def chain(rng):
    # 1,000 nodes in a single line going left. Deleting some of them cuts the line into many pieces.
    values = list(range(1, 1001))
    rng.shuffle(values)
    root = [values[0], None, None]
    cur = root
    for i in range(1, 1000):
        child = [values[i], None, None]
        cur[1] = child
        cur = child
    return {"root": _serialize(root), "to_delete": rng.sample(range(1, 1001), 150)}
