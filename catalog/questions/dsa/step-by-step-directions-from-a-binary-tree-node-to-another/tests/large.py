"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100000


def _serialize(values, left, right):
    # Level order with null gaps, as tree<int> arguments are written. left[i] and right[i] are node indexes, -1 for none.
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (left[node], right[node]):
            if child < 0:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # A random binary tree of 100,000 nodes, with values shuffled and two distinct nodes picked at random.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    left = [-1] * N
    right = [-1] * N
    slots = [(0, 0), (0, 1)]
    for node in range(1, N):
        k = rng.int(0, len(slots) - 1)
        slots[k], slots[-1] = slots[-1], slots[k]
        parent, side = slots.pop()
        if side == 0:
            left[parent] = node
        else:
            right[parent] = node
        slots.append((node, 0))
        slots.append((node, 1))
    start, dest = rng.sample(values, 2)
    return {"root": _serialize(values, left, right), "start_value": start, "dest_value": dest}


def left_chain(rng):
    # Node i is the left child of node i - 1: one path of 100,000 nodes. Start at the bottom, go to a random ancestor.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    left = list(range(1, N)) + [-1]
    right = [-1] * N
    start = values[N - 1]
    dest = values[rng.int(0, N - 2)]
    return {"root": _serialize(values, left, right), "start_value": start, "dest_value": dest}
