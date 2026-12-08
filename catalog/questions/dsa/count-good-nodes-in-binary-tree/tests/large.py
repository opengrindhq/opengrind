"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _level_order(values, left, right):
    # Each node's two child slots are written in breadth-first order, with null for a missing child.
    out = [values[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (left[node], right[node]):
            if child >= 0:
                out.append(values[child])
                queue.append(child)
            else:
                out.append(None)
    while out and out[-1] is None:
        out.pop()
    return out


def deep_chain(rng):
    # Every node has only a left child, so the depth is the full size of the tree. The values rise
    # going down, so a walk up from any node runs all the way to the root.
    values = sorted(rng.int(-10_000, 10_000) for _ in range(N))
    left = list(range(1, N)) + [-1]
    right = [-1] * N
    return {"root": _level_order(values, left, right)}


def random_shape(rng):
    # Each new node goes into a random free child slot of the tree built so far.
    values = [rng.int(-10_000, 10_000) for _ in range(N)]
    left = [-1] * N
    right = [-1] * N
    slots = [(0, 0), (0, 1)]
    for child in range(1, N):
        j = rng.int(0, len(slots) - 1)
        slots[j], slots[-1] = slots[-1], slots[j]
        parent, side = slots.pop()
        if side == 0:
            left[parent] = child
        else:
            right[parent] = child
        slots.append((child, 0))
        slots.append((child, 1))
    return {"root": _level_order(values, left, right)}


def complete_equal(rng):
    # A full tree in heap order, with every value at the largest allowed, so every node is good.
    left = [2 * i + 1 if 2 * i + 1 < N else -1 for i in range(N)]
    right = [2 * i + 2 if 2 * i + 2 < N else -1 for i in range(N)]
    values = [10_000] * N
    return {"root": _level_order(values, left, right)}
