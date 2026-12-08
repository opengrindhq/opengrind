"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name, with the tree in level order (None for a missing child). Expected outputs are computed
by the build, never written here."""


def _level_order(left, right, values):
    # Breadth-first walk over the built nodes; a missing child is written as None so the gaps stay.
    out, queue, i = [], [0], 0
    while i < len(queue):
        node = queue[i]
        i += 1
        if node == -1:
            out.append(None)
            continue
        out.append(values[node])
        queue.append(left[node])
        queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return out


def random_full(rng):
    # Starts from one leaf and gives a random leaf two children, again and again, so every node has zero or two
    # children. The answer is true.
    left, right, leaves = [-1], [-1], [0]
    while len(left) < 99_999:
        j = rng.int(0, len(leaves) - 1)
        leaves[j], leaves[-1] = leaves[-1], leaves[j]
        node = leaves.pop()
        for side in (0, 1):
            child = len(left)
            left.append(-1)
            right.append(-1)
            leaves.append(child)
            if side == 0:
                left[node] = child
            else:
                right[node] = child
    values = [rng.int(1, 1_000_000_000) for _ in range(len(left))]
    return {"root": _level_order(left, right, values)}


def random_tree(rng):
    # Each node gets a left and a right child about two times in three, so almost every tree has a node with
    # one child. The answer is false.
    left, right, queue = [-1], [-1], [0]
    head = 0
    while head < len(queue) and len(left) < 99_000:
        node = queue[head]
        head += 1
        for side in (0, 1):
            if rng.int(0, 2) > 0:
                child = len(left)
                left.append(-1)
                right.append(-1)
                queue.append(child)
                if side == 0:
                    left[node] = child
                else:
                    right[node] = child
    values = [rng.int(1, 1_000_000_000) for _ in range(len(left))]
    return {"root": _level_order(left, right, values)}


def left_chain(rng):
    # One chain of 100,000 nodes, each with a left child only. The answer is false, and the depth is the node count.
    values = [rng.int(1, 1_000_000_000) for _ in range(100_000)]
    root = [values[0]]
    for v in values[1:]:
        root.append(v)
        root.append(None)
    root.pop()
    return {"root": root}
