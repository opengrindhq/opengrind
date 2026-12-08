"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 999


def _tree_arrays(rng, n):
    # A random tree of n nodes: node 0 is the root, and each new node takes a free child slot.
    vals = [rng.int(-100, 100) for _ in range(n)]
    children = [[-1, -1] for _ in range(n)]
    free = [(0, 0), (0, 1)]
    for i in range(1, n):
        parent, side = free.pop(rng.int(0, len(free) - 1))
        children[parent][side] = i
        free.append((i, 0))
        free.append((i, 1))
    return vals, children


def _symmetric(rng, m):
    # Root, then a random left half of m nodes, and a right half that is its mirror image.
    half_vals, half = _tree_arrays(rng, m)
    vals = [rng.int(-100, 100)] + half_vals + half_vals
    left, right = [-1] * (1 + 2 * m), [-1] * (1 + 2 * m)
    if m:
        left[0], right[0] = 1, 1 + m
    for k in range(m):
        a, b = half[k]
        left[1 + k] = 1 + a if a >= 0 else -1
        right[1 + k] = 1 + b if b >= 0 else -1
        left[1 + m + k] = 1 + m + b if b >= 0 else -1
        right[1 + m + k] = 1 + m + a if a >= 0 else -1
    return vals, left, right


def _encode(vals, left, right):
    # Level order, with null for each missing child of a node that exists.
    out, queue = [], [0]
    while queue:
        node = queue.pop(0)
        if node == -1:
            out.append(None)
        else:
            out.append(vals[node])
            queue.append(left[node])
            queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return out


def symmetric_big(rng):
    return {"root": _encode(*_symmetric(rng, (N - 1) // 2))}


def symmetric_big_broken(rng):
    vals, left, right = _symmetric(rng, (N - 1) // 2)
    m = (N - 1) // 2
    spot = rng.int(1 + m, N - 1)
    vals[spot] = vals[spot] + 1 if vals[spot] < 100 else vals[spot] - 1
    return {"root": _encode(vals, left, right)}


def left_chain_big(rng):
    # Only left children all the way down, 999 nodes deep.
    vals = [rng.int(-100, 100) for _ in range(N)]
    left = [i + 1 if i + 1 < N else -1 for i in range(N)]
    right = [-1] * N
    return {"root": _encode(vals, left, right)}


def symmetric_small(rng):
    m = rng.int(0, 20)
    vals, left, right = _symmetric(rng, m)
    if rng.int(0, 1) and m:
        spot = rng.int(1 + m, len(vals) - 1)
        vals[spot] = vals[spot] + 1 if vals[spot] < 100 else vals[spot] - 1
    return {"root": _encode(vals, left, right)}
