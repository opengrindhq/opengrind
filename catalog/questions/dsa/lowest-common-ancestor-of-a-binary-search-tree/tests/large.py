"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _distinct(rng, n):
    values = set()
    while len(values) < n:
        values.add(rng.int(-1_000_000_000, 1_000_000_000))
    return list(values)


def _serialize(values, left, right):
    """Level order: each real node's two child slots are written, with a gap for a missing child.
    Slots under a gap are not written. Trailing gaps are dropped. Returns the array and each node's index."""
    slots = [0]
    out, pos = [], {}
    i = 0
    while i < len(slots):
        node = slots[i]
        i += 1
        if node is None:
            out.append(None)
            continue
        pos[node] = len(out)
        out.append(values[node])
        slots.append(left[node])
        slots.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return out, pos


def big_balanced(rng):
    n = N
    values = sorted(_distinct(rng, n))
    # A complete tree in heap order: node i has children 2i+1 and 2i+2. In-order order gets the sorted values.
    order = []

    def walk(i):
        if i < n:
            walk(2 * i + 1)
            order.append(i)
            walk(2 * i + 2)

    walk(0)
    tree_value = [None] * n
    for k, i in enumerate(order):
        tree_value[i] = values[k]
    left = [2 * i + 1 if 2 * i + 1 < n else None for i in range(n)]
    right = [2 * i + 2 if 2 * i + 2 < n else None for i in range(n)]
    out, pos = _serialize(tree_value, left, right)
    p = rng.int(0, n - 1)
    q = rng.int(0, n - 1)
    if q == p:
        q = (p + 1) % n
    return {"root": out, "p": f"root[{pos[p]}]", "q": f"root[{pos[q]}]"}


def big_chain(rng):
    n = N
    values = sorted(_distinct(rng, n))
    left = [None] * n
    right = [i + 1 if i + 1 < n else None for i in range(n)]
    out, pos = _serialize(values, left, right)
    a = rng.int(0, n - 2)
    b = rng.int(a + 1, n - 1)
    if rng.int(0, 1):
        a, b = b, a
    return {"root": out, "p": f"root[{pos[a]}]", "q": f"root[{pos[b]}]"}


def big_random(rng):
    n = N
    values = _distinct(rng, n)
    rng.shuffle(values)
    left = [None] * n
    right = [None] * n
    for node in range(1, n):
        cur = 0
        while True:
            if values[node] < values[cur]:
                if left[cur] is None:
                    left[cur] = node
                    break
                cur = left[cur]
            else:
                if right[cur] is None:
                    right[cur] = node
                    break
                cur = right[cur]
    out, pos = _serialize(values, left, right)
    a = rng.int(0, n - 1)
    b = rng.int(0, n - 1)
    if a == b:
        b = (a + 1) % n
    return {"root": out, "p": f"root[{pos[a]}]", "q": f"root[{pos[b]}]"}


def big_caterpillar(rng):
    """A spine that runs down the right side, with one extra value hanging to the left of each spine node.
    Deep (about n/2 levels) but not a chain."""
    n = N
    values = sorted(_distinct(rng, n))
    left = [None] * n
    right = [None] * n
    for k in range(0, n - 2, 2):
        right[k] = k + 2
    for k in range(1, n, 2):
        if k + 1 < n:
            left[k + 1] = k
        else:
            right[k - 1] = k
    out, pos = _serialize(values, left, right)
    a = rng.int(0, n - 1)
    b = rng.int(0, n - 1)
    if a == b:
        b = (a + 1) % n
    return {"root": out, "p": f"root[{pos[a]}]", "q": f"root[{pos[b]}]"}
