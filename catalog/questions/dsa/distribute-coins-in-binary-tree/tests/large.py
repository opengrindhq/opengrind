"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are written level by level, with null for a missing child.
Expected outputs are computed by the build, never written here."""

N = 100


def _level_order(values, kids):
    # values[i] is node i's coins; kids[i] holds node i's left and right child (or None).
    out = [values[0]]
    queue = [0]
    for node in queue:
        for child in kids[node]:
            if child is None:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return out


def deep_chain(rng):
    # A straight line of 100 nodes down the left side, with every coin at the bottom.
    values = [0] * N
    values[N - 1] = N
    kids = [[None, None] for _ in range(N)]
    for i in range(N - 1):
        kids[i][0] = i + 1
    return {"root": _level_order(values, kids)}


def random_shape(rng):
    # A random binary tree of 100 nodes, with 100 coins scattered at random over its nodes.
    kids = [[None, None] for _ in range(N)]
    open_slots = [0]
    for i in range(1, N):
        j = rng.int(0, len(open_slots) - 1)
        parent = open_slots[j]
        side = rng.int(0, 1)
        if kids[parent][side] is not None:
            side = 1 - side
        kids[parent][side] = i
        if kids[parent][0] is not None and kids[parent][1] is not None:
            open_slots[j] = open_slots[-1]
            open_slots.pop()
        open_slots.append(i)
    values = [0] * N
    for _ in range(N):
        values[rng.int(0, N - 1)] += 1
    return {"root": _level_order(values, kids)}


def far_leaf(rng):
    # A complete tree of 100 nodes, written level by level, with all 100 coins on the last node.
    out = [0] * N
    out[N - 1] = N
    return {"root": out}
