"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def level_order(values, left, right):
    # Level order with None for each missing child, trailing Nones dropped.
    out = [values[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (left[node], right[node]):
            if child < 0:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return out


def random_shape(rng, n):
    # Attach each new node to a random free slot, so the shape is random and mostly bushy.
    left = [-1] * n
    right = [-1] * n
    free = [(0, 0), (0, 1)]
    for child in range(1, n):
        pick = rng.int(0, len(free) - 1)
        parent, side = free[pick]
        free[pick] = free[-1]
        free.pop()
        if side == 0:
            left[parent] = child
        else:
            right[parent] = child
        free.append((child, 0))
        free.append((child, 1))
    return left, right


def random_tree(rng):
    left, right = random_shape(rng, N)
    values = [rng.int(1, 100) for _ in range(N)]
    return {"root": level_order(values, left, right)}


def small_random_tree(rng):
    n = rng.int(1, 60)
    left, right = random_shape(rng, n)
    values = [rng.int(1, 100) for _ in range(n)]
    return {"root": level_order(values, left, right)}


def zigzag_chain(rng):
    # One chain where each node has a single child, alternating sides: the whole chain zigzags.
    left = [-1] * N
    right = [-1] * N
    for i in range(N - 1):
        if i % 2 == 0:
            left[i] = i + 1
        else:
            right[i] = i + 1
    values = [rng.int(1, 100) for _ in range(N)]
    return {"root": level_order(values, left, right)}


def straight_chain(rng):
    # One chain going left all the way down: no step ever switches sides.
    left = [-1] * N
    right = [-1] * N
    for i in range(N - 1):
        left[i] = i + 1
    values = [rng.int(1, 100) for _ in range(N)]
    return {"root": level_order(values, left, right)}
