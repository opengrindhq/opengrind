"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 99  # the largest odd n within the limit of 100


def _level_order(nodes):
    # nodes[i] is [value, left, right], where left and right are indexes into nodes or None. Node 0 is the root.
    out, queue, head = [], [0], 0
    while head < len(queue):
        here = queue[head]
        head += 1
        if here is None:
            out.append(None)
            continue
        value, left, right = nodes[here]
        out.append(value)
        queue.append(left)
        queue.append(right)
    return out


def random_shape(rng):
    values = list(range(1, N + 1))
    rng.shuffle(values)
    nodes = [[values[0], None, None]]
    open_slots = [(0, 1), (0, 2)]  # (node, child position: 1 left, 2 right)
    for k in range(1, N):
        parent, position = open_slots.pop(rng.int(0, len(open_slots) - 1))
        nodes.append([values[k], None, None])
        nodes[parent][position] = k
        open_slots += [(k, 1), (k, 2)]
    return {"root": _level_order(nodes), "n": N, "x": rng.int(1, N)}


def full_tree(rng):
    values = list(range(1, N + 1))
    rng.shuffle(values)
    nodes = []
    for k in range(N):
        left = 2 * k + 1 if 2 * k + 1 < N else None
        right = 2 * k + 2 if 2 * k + 2 < N else None
        nodes.append([values[k], left, right])
    return {"root": _level_order(nodes), "n": N, "x": rng.int(1, N)}


def chain_tree(rng):
    values = list(range(1, N + 1))
    rng.shuffle(values)
    nodes = [[values[k], k + 1 if k + 1 < N else None, None] for k in range(N)]
    return {"root": _level_order(nodes), "n": N, "x": rng.int(1, N)}
