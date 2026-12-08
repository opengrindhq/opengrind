"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def tree_list(rng, n, one_percent, attach):
    # Build n nodes in order. Each new node hangs off a random open side of an earlier node, or, for
    # "chain", off the node just before it on the left. Then write the tree in level order, with null
    # for each missing child and no trailing nulls.
    values = [1 if rng.int(1, 100) <= one_percent else 0 for _ in range(n)]
    left = [None] * n
    right = [None] * n
    slots = [(0, "left"), (0, "right")]
    for i in range(1, n):
        if attach == "chain":
            parent, side = i - 1, "left"
        else:
            parent, side = slots.pop(rng.int(0, len(slots) - 1))
        if side == "left":
            left[parent] = i
        else:
            right[parent] = i
        slots.append((i, "left"))
        slots.append((i, "right"))
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append(None)
            continue
        out.append(values[node])
        queue.append(left[node])
        queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # 200 nodes, about 30 percent of them 1s, attached at random.
    return {"root": tree_list(rng, 200, 30, "random")}


def long_chain(rng):
    # 200 nodes in one left-leaning chain, with about 2 percent of them 1s.
    return {"root": tree_list(rng, 200, 2, "chain")}


def sparse_tree(rng):
    # 200 nodes attached at random, with about 3 percent of them 1s.
    return {"root": tree_list(rng, 200, 3, "random")}
