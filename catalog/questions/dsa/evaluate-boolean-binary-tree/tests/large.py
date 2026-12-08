"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are written in level order, with null for a missing child.
Expected outputs are computed by the build, never written here."""


def _serialize(left, right, vals):
    # Level order: every node that exists writes its value and enqueues its two child slots.
    out, queue, head = [], [0], 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append(None)
            continue
        out.append(vals[node])
        queue.append(left.get(node))
        queue.append(right.get(node))
    while out[-1] is None:
        out.pop()
    return out


def _full_tree(rng, internal, balanced=False, fixed=None):
    # A full tree with `internal` inner nodes. Each inner node has two children; leaves are 0 or 1.
    left, right, vals = {}, {}, [0]
    leaves = [0]
    for _ in range(internal):
        pick = 0 if balanced else rng.int(0, len(leaves) - 1)
        node = leaves.pop(pick)
        a, b = len(vals), len(vals) + 1
        vals += [0, 0]
        left[node], right[node] = a, b
        leaves += [a, b]
    for node in range(len(vals)):
        if node in left:
            vals[node] = fixed[0] if fixed else rng.int(2, 3)
        else:
            vals[node] = fixed[1] if fixed else rng.int(0, 1)
    return _serialize(left, right, vals)


def _chain(rng, internal):
    # Inner nodes in a straight line down the right side: the tree is `internal` levels deep.
    left, right, vals = {}, {}, [0]
    node = 0
    for _ in range(internal):
        a, b = len(vals), len(vals) + 1
        vals += [0, 0]
        left[node], right[node] = a, b
        node = b
    for i in range(len(vals)):
        vals[i] = rng.int(2, 3) if i in left else rng.int(0, 1)
    return _serialize(left, right, vals)


def deep_chain(rng):
    return {"root": _chain(rng, 499)}


def random_tree(rng):
    return {"root": _full_tree(rng, 250)}


def max_random_tree(rng):
    return {"root": _full_tree(rng, 499)}


def all_and(rng):
    # Balanced, every inner node AND and every leaf true: the answer is true at every level.
    return {"root": _full_tree(rng, 499, balanced=True, fixed=(3, 1))}
