"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
A tree is written in level order: each present node takes two slots, left then right, in the order the
nodes appear, and a missing child is null."""


def _serialize(root):
    out, queue, front = [], [root], 0
    while front < len(queue):
        node = queue[front]
        front += 1
        if node is None:
            out.append(None)
            continue
        out.append(node[0])
        queue.append(node[1])
        queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def _insert(root, value):
    # Walks down from the root and hangs the value where a search for it would end.
    node = root
    while True:
        side = 1 if value < node[0] else 2
        if node[side] is None:
            node[side] = [value, None, None]
            return
        node = node[side]


def random_bst(rng):
    values = list(range(-10_000, 10_001))
    rng.shuffle(values)
    root = [values[0], None, None]
    for value in values[1:10_000]:
        _insert(root, value)
    return {"root": _serialize(root), "k": rng.int(-100_000, 100_000)}


def tall_chain(rng):
    # Even values only, in a straight line. An odd target has no pair, so every node has to be checked.
    values = list(range(10_000, -10_001, -2))  # 10,001 even values, largest first
    values.pop(rng.int(0, len(values) - 1))
    root = [values[0], None, None]
    node = root
    for value in values[1:]:
        child = [value, None, None]
        node[1] = child
        node = child
    return {"root": _serialize(root), "k": 9_999}
