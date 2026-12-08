"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _insert_all(values):
    # Plain binary search tree as [value, left, right] lists, built by inserting in the given order.
    root = None
    for v in values:
        if root is None:
            root = [v, None, None]
            continue
        node = root
        while True:
            side = 1 if v < node[0] else 2
            if node[side] is None:
                node[side] = [v, None, None]
                break
            node = node[side]
    return root


def _level_order(root):
    out, queue, head = [], [root], 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append(None)
            continue
        out.append(node[0])
        queue.append(node[1])
        queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def random_bst(rng):
    values = rng.sample(range(1, 100_001), N)
    rng.shuffle(values)
    return {"root": _level_order(_insert_all(values))}


def right_chain(rng):
    # Inserting in increasing order gives one long chain going right.
    values = sorted(rng.sample(range(1, 100_001), N))
    return {"root": _level_order(_insert_all(values))}


def nearly_sorted_insert(rng):
    # Shuffle inside blocks of 100 so the tree is tall and uneven, but not a single chain.
    values = sorted(rng.sample(range(1, 100_001), N))
    blocks = [values[i:i + 100] for i in range(0, N, 100)]
    for block in blocks:
        rng.shuffle(block)
    order = [v for block in blocks for v in block]
    return {"root": _level_order(_insert_all(order))}
