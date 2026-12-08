"""Generators for the random and large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

VALUE_MAX = 100_000


def _level_order(root, left, right):
    # Level order with None for each gap, trailing gaps dropped, as the tree format expects.
    out = []
    queue = [root]
    i = 0
    while i < len(queue):
        v = queue[i]
        i += 1
        if v is None:
            out.append(None)
            continue
        out.append(v)
        queue.append(left.get(v))
        queue.append(right.get(v))
    while out and out[-1] is None:
        out.pop()
    return out


def _random_tree(rng, n):
    # Insert n distinct random values in random order, which gives a tree of typical depth.
    vals = rng.sample(list(range(1, VALUE_MAX + 1)), n)
    left, right = {}, {}
    for v in vals[1:]:
        cur = vals[0]
        while True:
            side = left if v < cur else right
            if cur in side:
                cur = side[cur]
            else:
                side[cur] = v
                break
    return vals[0], left, right, vals


def _answer(rng, root, left, right, vals):
    return {"root": _level_order(root, left, right), "key": vals[rng.int(0, len(vals) - 1)]}


def random_small(rng):
    return _answer(rng, *_random_tree(rng, rng.int(2, 30)))


def random_big(rng):
    return _answer(rng, *_random_tree(rng, 10_000))


def skewed_big(rng):
    # Every node has only a right child: a chain 10,000 levels deep.
    vals = rng.sample(list(range(1, VALUE_MAX + 1)), 10_000)
    vals.sort()
    left, right = {}, {}
    for a, b in zip(vals, vals[1:]):
        right[a] = b
    return {"root": _level_order(vals[0], left, right), "key": vals[rng.int(0, len(vals) - 1)]}
