"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 99_999


def random_tree(rng):
    vals = [rng.int(1, 10_000) for _ in range(N)]
    left = [None] * N
    right = [None] * N
    slots = [(0, 0), (0, 1)]
    for i in range(1, N):
        k = rng.int(0, len(slots) - 1)
        slots[k], slots[-1] = slots[-1], slots[k]
        parent, side = slots.pop()
        if side == 0:
            left[parent] = i
        else:
            right[parent] = i
        slots.append((i, 0))
        slots.append((i, 1))
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        x = queue[head]
        head += 1
        if x is None:
            out.append(None)
            continue
        out.append(vals[x])
        queue.append(left[x])
        queue.append(right[x])
    return {"root": out}


def left_chain(rng):
    # Every node has only a left child: the deepest left leaf is the last node.
    vals = [rng.int(1, 10_000) for _ in range(N)]
    left = [i + 1 if i + 1 < N else None for i in range(N)]
    right = [None] * N
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        x = queue[head]
        head += 1
        if x is None:
            out.append(None)
            continue
        out.append(vals[x])
        queue.append(left[x])
        queue.append(right[x])
    return {"root": out}


def perfect_tree(rng):
    # A full tree of 2^16 - 1 nodes, every value at the limit.
    n = 65_535
    vals = [10_000] * n
    left = [2 * i + 1 if 2 * i + 1 < n else None for i in range(n)]
    right = [2 * i + 2 if 2 * i + 2 < n else None for i in range(n)]
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        x = queue[head]
        head += 1
        if x is None:
            out.append(None)
            continue
        out.append(vals[x])
        queue.append(left[x])
        queue.append(right[x])
    return {"root": out}
