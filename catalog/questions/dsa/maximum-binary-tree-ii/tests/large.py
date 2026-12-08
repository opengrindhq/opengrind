"""Generators for the large and random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""


def _build(values):
    # The tree a list makes: the largest value is the root, with the values before and after it on each side.
    if not values:
        return None
    top = values.index(max(values))
    return (values[top], _build(values[:top]), _build(values[top + 1:]))


def _level_order(node):
    out, queue = [], [node]
    while queue:
        cur = queue.pop(0)
        if cur is None:
            out.append(None)
        else:
            out.append(cur[0])
            queue.append(cur[1])
            queue.append(cur[2])
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree_max(rng):
    # 99 nodes built from a shuffled list, with the new value the one left over, so it is never in the tree.
    values = list(range(1, 101))
    rng.shuffle(values)
    return {"root": _level_order(_build(values[1:])), "val": values[0]}


def chain_down(rng):
    # Values fall away from the root, so the tree is one long right side, 99 nodes deep. The new value is smallest.
    return {"root": _level_order(_build(list(range(100, 1, -1)))), "val": 1}


def chain_up(rng):
    # Values climb toward the root, so the tree is one long left side. The new value is the largest.
    return {"root": _level_order(_build(list(range(1, 100)))), "val": 100}


def random_tree_small(rng):
    # A few nodes, from a shuffled list, with one value left over for the new value.
    values = list(range(1, 101))
    rng.shuffle(values)
    count = rng.int(3, 12)
    return {"root": _level_order(_build(values[1:count + 1])), "val": values[0]}
