"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are level order with null gaps. Expected outputs are computed by the build."""


def random_small(rng):
    n = rng.int(8, 14)
    vals = [rng.int(-1000, 1000) for _ in range(n)]
    left = [-1] * n
    right = [-1] * n
    slots = [0, 1]  # open child positions, encoded as 2 * parent + side (0 left, 1 right)
    for i in range(1, n):
        k = rng.int(0, len(slots) - 1)
        s = slots[k]
        slots[k] = slots[-1]
        slots.pop()
        if s % 2 == 0:
            left[s // 2] = i
        else:
            right[s // 2] = i
        slots.append(2 * i)
        slots.append(2 * i + 1)
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node == -1:
            out.append(None)
            continue
        out.append(vals[node])
        queue.append(left[node])
        queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def random_big(rng):
    n = 10000
    vals = [rng.int(-1000, 1000) for _ in range(n)]
    left = [-1] * n
    right = [-1] * n
    slots = [0, 1]
    for i in range(1, n):
        k = rng.int(0, len(slots) - 1)
        s = slots[k]
        slots[k] = slots[-1]
        slots.pop()
        if s % 2 == 0:
            left[s // 2] = i
        else:
            right[s // 2] = i
        slots.append(2 * i)
        slots.append(2 * i + 1)
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node == -1:
            out.append(None)
            continue
        out.append(vals[node])
        queue.append(left[node])
        queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def right_chain_big(rng):
    # A straight chain of 10,000 nodes going right: the tree is as deep as it is wide.
    n = 10000
    out = []
    for i in range(n):
        out.append(rng.int(-1000, 1000))
        if i < n - 1:
            out.append(None)
    return {"root": out}
