"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. A tree is written in level order: each node's left and right slots follow the
slots of the nodes before it, and a missing child is null (so gaps count in positions)."""


def _serialize(root):
    # Node = [value, left, right]. Returns the level-order list and each node's index in it.
    out, position, queue = [], {}, [root]
    while queue:
        node = queue.pop(0)
        if node is None:
            out.append(None)
            continue
        position[id(node)] = len(out)
        out.append(node[0])
        queue.append(node[1])
        queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out, position


def random_tree(rng):
    # Up to 500 nodes with distinct values, most children present, no deeper than 12 levels.
    values = list(range(0, 501))
    rng.shuffle(values)
    root = [values[0], None, None]
    nodes = [root]
    frontier = [(root, 0)]
    while len(nodes) < 500 and frontier:
        node, depth = frontier.pop(0)
        if depth >= 11:
            continue
        for side in (1, 2):
            if len(nodes) < 500 and rng.int(1, 10) <= 9:
                child = [values[len(nodes)], None, None]
                node[side] = child
                nodes.append(child)
                frontier.append((child, depth + 1))
    arr, position = _serialize(root)
    target = nodes[rng.int(0, len(nodes) - 1)]
    return {"root": arr, "target": "root[%d]" % position[id(target)], "k": rng.int(3, 12)}


def complete_tree(rng):
    # A full tree of 500 nodes: every level is filled, so each node has many nodes around it at one distance.
    values = list(range(0, 500))
    rng.shuffle(values)
    return {"root": values, "target": "root[%d]" % rng.int(0, 499), "k": rng.int(4, 9)}


def zigzag_chain(rng):
    # One path that turns right and left at each step, so the tree is as skewed as the level order allows.
    values = list(range(0, 501))
    rng.shuffle(values)
    root = [values[0], None, None]
    path = [root]
    cur = root
    for step in range(11):
        child = [values[step + 1], None, None]
        cur[2 if step % 2 == 0 else 1] = child
        path.append(child)
        cur = child
    arr, position = _serialize(root)
    target = path[rng.int(0, len(path) - 1)]
    return {"root": arr, "target": "root[%d]" % position[id(target)], "k": rng.int(2, 8)}
