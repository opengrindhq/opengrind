'''Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.'''

N = 100_000


def _shuffled_values(rng):
    vals = list(range(1, N + 1))
    rng.shuffle(vals)
    return vals


def _level_order(vals, left, right):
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
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    vals = _shuffled_values(rng)
    n = len(vals)
    left = [None] * n
    right = [None] * n
    open_nodes = [0]
    for i in range(1, n):
        j = rng.int(0, len(open_nodes) - 1)
        p = open_nodes[j]
        if left[p] is None:
            left[p] = i
        else:
            right[p] = i
        if left[p] is not None and right[p] is not None:
            open_nodes[j] = open_nodes[-1]
            open_nodes.pop()
        open_nodes.append(i)
    return {'root': _level_order(vals, left, right)}


def chain_tree(rng):
    vals = _shuffled_values(rng)
    out = []
    for k, v in enumerate(vals):
        if k:
            out.append(None)
        out.append(v)
    return {'root': out}


def complete_descending(rng):
    # A full tree in level order, values from 100,000 down to 1.
    return {'root': list(range(N, 0, -1))}
