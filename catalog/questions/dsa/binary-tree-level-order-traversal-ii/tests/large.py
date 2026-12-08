"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def _random_shape(rng, n):
    # Attach node k under a random open child slot of an earlier node, so every shape is possible.
    left = [-1] * n
    right = [-1] * n
    open_slots = [(0, 0), (0, 1)]
    for k in range(1, n):
        idx = rng.int(0, len(open_slots) - 1)
        node, side = open_slots[idx]
        open_slots[idx] = open_slots[-1]
        open_slots.pop()
        if side == 0:
            left[node] = k
        else:
            right[node] = k
        open_slots.append((k, 0))
        open_slots.append((k, 1))
    return left, right


def _level_order(values, left, right):
    # Level-order array with null gaps for missing children, trailing nulls dropped.
    out = [values[0]]
    queue = [0]
    qi = 0
    while qi < len(queue):
        node = queue[qi]
        qi += 1
        for child in (left[node], right[node]):
            if child < 0:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    values = [rng.int(-1000, 1000) for _ in range(N)]
    left, right = _random_shape(rng, N)
    return {"root": _level_order(values, left, right)}


def extreme_tree(rng):
    values = [1000 if rng.int(0, 1) else -1000 for _ in range(N)]
    left, right = _random_shape(rng, N)
    return {"root": _level_order(values, left, right)}


def chain_tree(rng):
    # One left chain of 2000 nodes: each node's only child is its left child.
    values = [rng.int(-1000, 1000) for _ in range(N)]
    out = [values[0]]
    for i in range(1, N):
        out.append(values[i])
        if i < N - 1:
            out.append(None)
    return {"root": out}
