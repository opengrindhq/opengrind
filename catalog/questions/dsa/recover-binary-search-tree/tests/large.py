"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# Distinct values, all inside the 32-bit range and the statement's sizes.
POOL = [3 * i - 1500 for i in range(2000)]


def _build(values):
    # Insert the values one by one into a search tree. Nodes are their own values; children are kept in two maps.
    left = {}
    right = {}
    root = values[0]
    for v in values[1:]:
        node = root
        while True:
            if v < node:
                if node in left:
                    node = left[node]
                else:
                    left[node] = v
                    break
            else:
                if node in right:
                    node = right[node]
                else:
                    right[node] = v
                    break
    return root, left, right


def _level_order(root, left, right):
    # Level order with null gaps, trailing nulls removed. A missing node has no children of its own.
    out = []
    queue = [root]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append(None)
            continue
        out.append(node)
        queue.append(left.get(node))
        queue.append(right.get(node))
    while out and out[-1] is None:
        out.pop()
    return out


def _swap_two(rng, values, out):
    # Swap two distinct values in the level-order list: the structure stays the same, the order breaks.
    i = rng.int(0, len(values) - 1)
    j = rng.int(0, len(values) - 2)
    if j >= i:
        j += 1
    a, b = values[i], values[j]
    return [b if x == a else a if x == b else x for x in out]


def random_wide(rng):
    values = rng.sample(POOL, 1000)
    root, left, right = _build(values)
    return {"root": _swap_two(rng, values, _level_order(root, left, right))}


def sorted_chain(rng):
    values = sorted(rng.sample(POOL, 1000))
    root, left, right = _build(values)
    return {"root": _swap_two(rng, values, _level_order(root, left, right))}


def random_small(rng):
    values = rng.sample(POOL, rng.int(2, 30))
    root, left, right = _build(values)
    return {"root": _swap_two(rng, values, _level_order(root, left, right))}
