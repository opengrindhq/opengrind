"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are level order with null gaps. Expected outputs are computed by the build.
Every tree is built so each internal node equals the sum of its children; the broken ones change one value."""


def random_small(rng):
    n = rng.int(8, 14)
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
    order = [0]
    i = 0
    while i < len(order):
        v = order[i]
        i += 1
        if left[v] != -1:
            order.append(left[v])
        if right[v] != -1:
            order.append(right[v])
    vals = [0] * n
    for v in reversed(order):
        if left[v] == -1 and right[v] == -1:
            vals[v] = rng.int(-3, 3)
        else:
            vals[v] = (vals[left[v]] if left[v] != -1 else 0) + (vals[right[v]] if right[v] != -1 else 0)
    if rng.int(0, 1) == 1:
        k = rng.int(0, n - 1)
        vals[k] += 1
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
    order = [0]
    i = 0
    while i < len(order):
        v = order[i]
        i += 1
        if left[v] != -1:
            order.append(left[v])
        if right[v] != -1:
            order.append(right[v])
    vals = [0] * n
    for v in reversed(order):
        if left[v] == -1 and right[v] == -1:
            vals[v] = rng.int(-3, 3)
        else:
            vals[v] = (vals[left[v]] if left[v] != -1 else 0) + (vals[right[v]] if right[v] != -1 else 0)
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


def random_big_broken(rng):
    n = 10000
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
    order = [0]
    i = 0
    while i < len(order):
        v = order[i]
        i += 1
        if left[v] != -1:
            order.append(left[v])
        if right[v] != -1:
            order.append(right[v])
    vals = [0] * n
    for v in reversed(order):
        if left[v] == -1 and right[v] == -1:
            vals[v] = rng.int(-3, 3)
        else:
            vals[v] = (vals[left[v]] if left[v] != -1 else 0) + (vals[right[v]] if right[v] != -1 else 0)
    # One value changed, deep in the tree: the rule now breaks at that node or at its parent.
    k = rng.int(n // 2, n - 1)
    vals[k] += 1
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
