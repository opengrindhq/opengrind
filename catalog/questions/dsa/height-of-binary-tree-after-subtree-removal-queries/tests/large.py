"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
M = 10_000


def _tree(rng, n, shape):
    """Return (values, left, right) for a tree of n nodes. Node 0 is the root; left and right hold child
    indices or None. shape is "random" (free slots picked at random) or "deep" (always the newest slot)."""
    values = list(range(1, n + 1))
    rng.shuffle(values)
    left = [None] * n
    right = [None] * n
    slots = [(0, 0), (0, 1)]
    for i in range(1, n):
        if shape == "deep":
            node, side = slots.pop()
        else:
            k = rng.int(0, len(slots) - 1)
            slots[k], slots[-1] = slots[-1], slots[k]
            node, side = slots.pop()
        if side == 0:
            left[node] = i
        else:
            right[node] = i
        slots.append((i, 0))
        slots.append((i, 1))
    return values, left, right


def _level_order(values, left, right):
    out = [values[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (left[node], right[node]):
            if child is None:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def _with_queries(rng, values, root_value_count):
    pool = [v for v in range(1, root_value_count + 1) if v != values[0]]
    return rng.sample(pool, M)


def random_tree(rng):
    values, left, right = _tree(rng, N, "random")
    return {"root": _level_order(values, left, right), "queries": _with_queries(rng, values, N)}


def deep_tree(rng):
    # One path of 100,000 nodes, each the child of the one before, so the height is 99,999.
    values, left, right = _tree(rng, N, "deep")
    return {"root": _level_order(values, left, right), "queries": _with_queries(rng, values, N)}


def balanced_tree(rng):
    # A perfect tree of 2^16 - 1 nodes, with random values on it.
    n = 65_535
    values = list(range(1, n + 1))
    rng.shuffle(values)
    left = [2 * i + 1 if 2 * i + 1 < n else None for i in range(n)]
    right = [2 * i + 2 if 2 * i + 2 < n else None for i in range(n)]
    return {"root": _level_order(values, left, right), "queries": _with_queries(rng, values, n)}
