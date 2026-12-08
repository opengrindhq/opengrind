"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.
A tree is given in level order, with None for each missing child."""

N = 100


def level_order(nodes):
    # nodes[i] is [value, left index or None, right index or None].
    out = [nodes[0][0]]
    queue = [0]
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        for child in (nodes[i][1], nodes[i][2]):
            if child is None:
                out.append(None)
            else:
                out.append(nodes[child][0])
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # Distinct values placed by ordinary search-tree insertion, so the shape is random.
    values = rng.sample(list(range(0, 1001)), N)
    nodes = [[values[0], None, None]]
    for v in values[1:]:
        at = 0
        while True:
            side = 2 if v > nodes[at][0] else 1
            if nodes[at][side] is None:
                nodes[at][side] = len(nodes)
                nodes.append([v, None, None])
                break
            at = nodes[at][side]
    return {"root": level_order(nodes)}


def left_chain(rng):
    # Each node has only a left child: the deepest possible tree of this size.
    tree = [N]
    for v in range(N - 1, 0, -1):
        tree += [v, None]
    while tree[-1] is None:
        tree.pop()
    return {"root": tree}


def right_chain(rng):
    # Each node has only a right child, already in order.
    tree = [1]
    for v in range(2, N + 1):
        tree += [None, v]
    return {"root": tree}
