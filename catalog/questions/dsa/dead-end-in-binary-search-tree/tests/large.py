# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Trees are built by inserting values, then written level by level with null for a missing child.
N = 100000


def _level_order(values):
    left = [-1]
    right = [-1]
    vals = [values[0]]
    for v in values[1:]:
        cur = 0
        while True:
            if v < vals[cur]:
                nxt = left[cur]
                if nxt == -1:
                    vals.append(v)
                    left.append(-1)
                    right.append(-1)
                    left[cur] = len(vals) - 1
                    break
            else:
                nxt = right[cur]
                if nxt == -1:
                    vals.append(v)
                    left.append(-1)
                    right.append(-1)
                    right[cur] = len(vals) - 1
                    break
            cur = nxt
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        cur = queue[head]
        head += 1
        for child in (left[cur], right[cur]):
            if child == -1:
                out.append(None)
            else:
                out.append(vals[child])
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    pool = list(range(1, N + 1))
    return {'root': _level_order(rng.sample(pool, 60000))}


def dense_random(rng):
    pool = list(range(1, N + 1))
    rng.shuffle(pool)
    return {'root': _level_order(pool[:80000])}


def long_chain(rng):
    # Sorted values make a chain leaning right: the deepest tree the limits allow.
    values = list(range(1, N + 1))
    out = [values[0]]
    for v in values[1:]:
        out.append(None)
        out.append(v)
    return {'root': out}
