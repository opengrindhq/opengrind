"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def _values(rng):
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return vals


def _nodes(vals):
    # A node is [value, left, right]; links are set afterwards.
    return [[v, None, None] for v in vals]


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


def complete_tree(rng):
    nodes = _nodes(_values(rng))
    for i in range(N):
        if 2 * i + 1 < N:
            nodes[i][1] = nodes[2 * i + 1]
        if 2 * i + 2 < N:
            nodes[i][2] = nodes[2 * i + 2]
    return {"root": _level_order(nodes[0]), "k": rng.int(1, N)}


def random_tree(rng):
    # Each new node takes a random free child slot among the nodes placed so far.
    nodes = _nodes(_values(rng))
    open_slots = [(0, 1), (0, 2)]
    for i in range(1, N):
        pick = rng.int(0, len(open_slots) - 1)
        parent, side = open_slots[pick]
        open_slots[pick] = open_slots[-1]
        open_slots.pop()
        nodes[parent][side] = nodes[i]
        open_slots.append((i, 1))
        open_slots.append((i, 2))
    return {"root": _level_order(nodes[0]), "k": rng.int(1, N)}


def left_chain(rng):
    # A long chain of left children from the root, with one leaf hanging off the root's right.
    vals = _values(rng)
    nodes = _nodes(vals)
    nodes[0][1] = nodes[2]
    nodes[0][2] = nodes[1]
    for i in range(2, N - 1):
        nodes[i][1] = nodes[i + 1]
    return {"root": _level_order(nodes[0]), "k": vals[rng.int(2, N - 1)]}
