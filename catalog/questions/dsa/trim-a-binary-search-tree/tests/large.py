"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here.
Every tree is a valid binary search tree: the values are handed out in order over the tree's shape."""

N = 10_000


def _level_order(values, left, right):
    # Walks the tree breadth first, writing None for each missing child, then drops trailing gaps.
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node < 0:
            out.append(None)
            continue
        out.append(values[node])
        queue.append(left[node])
        queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return out


def _random_shape(rng, n):
    # Each new node hangs off a random free slot, so the shapes vary from bushy to stringy.
    left = [-1] * n
    right = [-1] * n
    slots = [(0, 0), (0, 1)]
    for node in range(1, n):
        j = rng.int(0, len(slots) - 1)
        parent, side = slots[j]
        slots[j] = slots[-1]
        slots.pop()
        if side == 0:
            left[parent] = node
        else:
            right[parent] = node
        slots.append((node, 0))
        slots.append((node, 1))
    return left, right


def _in_order_values(left, right, sorted_values):
    # Gives the nodes the sorted values in in-order, which makes the shape a search tree.
    values = [None] * len(left)
    stack = []
    node = 0
    k = 0
    while stack or node != -1:
        while node != -1:
            stack.append(node)
            node = left[node]
        node = stack.pop()
        values[node] = sorted_values[k]
        k += 1
        node = right[node]
    return values


def _range_around(rng, v, lo_limit, hi_limit):
    # A range that contains v, so the trimmed tree is never empty.
    return rng.int(lo_limit, v), rng.int(v, hi_limit)


def random_small(rng):
    n = 12
    left, right = _random_shape(rng, n)
    vals = sorted(rng.sample(range(1, 40), n))
    values = _in_order_values(left, right, vals)
    low, high = _range_around(rng, vals[rng.int(0, n - 1)], 0, 40)
    return {"root": _level_order(values, left, right), "low": low, "high": high}


def random_wide(rng):
    n = 5000
    left, right = _random_shape(rng, n)
    vals = sorted(rng.sample(range(0, 10_001), n))
    values = _in_order_values(left, right, vals)
    low, high = _range_around(rng, vals[rng.int(0, n - 1)], 0, 10_000)
    return {"root": _level_order(values, left, right), "low": low, "high": high}


def balanced_full(rng):
    # A complete tree of 10,000 nodes whose values fill almost the whole range.
    left = [2 * i + 1 if 2 * i + 1 < N else -1 for i in range(N)]
    right = [2 * i + 2 if 2 * i + 2 < N else -1 for i in range(N)]
    vals = sorted(rng.sample(range(0, 10_001), N))
    values = _in_order_values(left, right, vals)
    low, high = _range_around(rng, vals[N // 2], 0, 10_000)
    return {"root": _level_order(values, left, right), "low": low, "high": high}


def chain_large(rng):
    # A right-leaning chain of 10,000 nodes with values 0 to 9,999: the cut falls in the middle.
    left = [-1] * N
    right = [i + 1 if i + 1 < N else -1 for i in range(N)]
    values = _in_order_values(left, right, list(range(N)))
    low = rng.int(0, 5000)
    high = rng.int(5000, 9999)
    return {"root": _level_order(values, left, right), "low": low, "high": high}
