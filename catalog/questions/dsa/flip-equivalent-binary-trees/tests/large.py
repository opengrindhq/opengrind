"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def shape(rng, n):
    # Attach n nodes at random, each to a free side of an earlier node. Returns the child index arrays.
    left = [None] * n
    right = [None] * n
    slots = [(0, "left"), (0, "right")]
    for i in range(1, n):
        parent, side = slots.pop(rng.int(0, len(slots) - 1))
        if side == "left":
            left[parent] = i
        else:
            right[parent] = i
        slots.append((i, "left"))
        slots.append((i, "right"))
    return left, right


def level_list(values, left, right):
    # Write the tree in level order, with null for each missing child and no trailing nulls.
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node is None:
            out.append(None)
            continue
        out.append(values[node])
        queue.append(left[node])
        queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return out


def random_flip(rng):
    values = list(range(N))
    rng.shuffle(values)
    left, right = shape(rng, N)
    left2, right2 = list(left), list(right)
    for i in range(N):
        if rng.int(0, 1) == 1:
            left2[i], right2[i] = right2[i], left2[i]
    return {"root1": level_list(values, left, right), "root2": level_list(values, left2, right2)}


def random_swap(rng):
    values = list(range(N))
    rng.shuffle(values)
    left, right = shape(rng, N)
    left2, right2 = list(left), list(right)
    for i in range(N):
        if rng.int(0, 1) == 1:
            left2[i], right2[i] = right2[i], left2[i]
    values2 = list(values)
    a = rng.int(0, N - 1)
    b = rng.int(0, N - 1)
    while b == a:
        b = rng.int(0, N - 1)
    values2[a], values2[b] = values2[b], values2[a]
    return {"root1": level_list(values, left, right), "root2": level_list(values2, left2, right2)}


def deep_chain(rng):
    values = list(range(N))
    rng.shuffle(values)
    down_left = [i + 1 if i + 1 < N else None for i in range(N)]
    down_right = [i + 1 if i + 1 < N else None for i in range(N)]
    none = [None] * N
    return {"root1": level_list(values, down_left, none), "root2": level_list(values, none, down_right)}
