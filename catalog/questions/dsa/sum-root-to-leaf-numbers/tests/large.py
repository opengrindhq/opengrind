"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here. A tree is given in
level order with null gaps, as the question describes."""


def _level_order(root, vals, left, right):
    out = [vals[root]]
    queue = [root]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (left[node], right[node]):
            if child is None:
                out.append(None)
            else:
                out.append(vals[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def zero_spine_bush(rng):
    spine = 900
    vals = {i: 0 for i in range(spine)}
    left = {i: (i + 1 if i + 1 < spine else None) for i in range(spine)}
    right = {i: None for i in range(spine)}
    nxt = spine
    for p in rng.sample(list(range(800, 900)), 6):
        r, a, b = nxt, nxt + 1, nxt + 2
        nxt += 3
        vals[r], vals[a], vals[b] = rng.int(1, 9), rng.int(1, 9), rng.int(0, 9)
        left[r], right[r] = a, None
        left[a], right[a] = None, b
        left[b], right[b] = None, None
        right[p] = r
    return {"root": _level_order(0, vals, left, right)}


def deep_leaf(rng):
    spine = 998
    vals = {i: 0 for i in range(spine)}
    vals[spine] = 7
    left = {i: i + 1 for i in range(spine)}
    left[spine] = None
    right = {i: None for i in range(spine + 1)}
    return {"root": _level_order(0, vals, left, right)}
