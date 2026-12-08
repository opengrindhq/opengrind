"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are written in level order, with null for a missing child."""

N = 100


def _shape(rng, n, mode):
    left = [-1] * n
    right = [-1] * n
    if mode == "random":
        free = [0]
        for i in range(1, n):
            j = rng.int(0, len(free) - 1)
            p = free[j]
            if left[p] == -1:
                left[p] = i
            else:
                right[p] = i
            if right[p] != -1:
                free[j] = free[-1]
                free.pop()
            free.append(i)
    elif mode == "left":
        for i in range(1, n):
            left[i - 1] = i
    else:
        for i in range(1, n):
            if i % 2 == 1:
                left[i - 1] = i
            else:
                right[i - 1] = i
    return left, right


def _level_order(values, left, right):
    out = []
    queue = [0]
    k = 0
    while k < len(queue):
        v = queue[k]
        k += 1
        if v == -1:
            out.append(None)
        else:
            out.append(values[v])
            queue.append(left[v])
            queue.append(right[v])
    while out and out[-1] is None:
        out.pop()
    return out


def _tree(rng, mode):
    values = rng.sample(range(-100, 101), N)
    left, right = _shape(rng, N, mode)
    return {"root": _level_order(values, left, right)}


def random_tree(rng):
    return _tree(rng, "random")


def left_chain(rng):
    return _tree(rng, "left")


def zigzag_tree(rng):
    return _tree(rng, "zigzag")
