"""Generators for the large and random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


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


def random_small(rng):
    n = 25
    left, right = _random_shape(rng, n)
    values = [rng.int(0, 1) for _ in range(n)]
    return {"root": _level_order(values, left, right)}


def random_wide(rng):
    left, right = _random_shape(rng, N)
    values = [rng.int(-200, 200) for _ in range(N)]
    return {"root": _level_order(values, left, right)}


def random_binary(rng):
    # Only two values, so the same small subtrees keep turning up.
    left, right = _random_shape(rng, N)
    values = [rng.int(0, 1) for _ in range(N)]
    return {"root": _level_order(values, left, right)}


def chain_large(rng):
    # One long leaning chain of 200s: every subtree has a different length, so nothing repeats.
    left = [i + 1 if i + 1 < N else -1 for i in range(N)]
    right = [-1] * N
    values = [200] * N
    return {"root": _level_order(values, left, right)}


def complete_large(rng):
    # A full tree of 4,095 nodes, all zeros: every level's subtrees repeat.
    n = 4095
    left = [2 * i + 1 if 2 * i + 1 < n else -1 for i in range(n)]
    right = [2 * i + 2 if 2 * i + 2 < n else -1 for i in range(n)]
    values = [0] * n
    return {"root": _level_order(values, left, right)}
