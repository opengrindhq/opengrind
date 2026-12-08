# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# The helpers turn a tree given by child indices into the level-order list the function receives.

def to_list(vals, left, right):
    out = [vals[0]]
    queue = [0]
    qi = 0
    while qi < len(queue):
        node = queue[qi]
        qi += 1
        for child in (left[node], right[node]):
            if child < 0:
                out.append(-1)
            else:
                out.append(vals[child])
                queue.append(child)
    while out and out[-1] == -1:
        out.pop()
    return out


def random_tree(rng, n):
    vals = [rng.int(0, 10000) for _ in range(n)]
    left = [-1] * n
    right = [-1] * n
    slots = [(0, 0), (0, 1)]
    for i in range(1, n):
        k = rng.int(0, len(slots) - 1)
        node, side = slots[k]
        slots[k] = slots[-1]
        slots.pop()
        if side == 0:
            left[node] = i
        else:
            right[node] = i
        slots.append((i, 0))
        slots.append((i, 1))
    return vals, left, right


def random_small_a(rng):
    vals, left, right = random_tree(rng, rng.int(5, 12))
    return {'tree': to_list(vals, left, right)}


def random_small_b(rng):
    vals, left, right = random_tree(rng, rng.int(20, 40))
    return {'tree': to_list(vals, left, right)}


def random_big(rng):
    vals, left, right = random_tree(rng, 49000)
    return {'tree': to_list(vals, left, right)}


def balanced_full(rng):
    # A complete tree of 32767 nodes: every level full, all leaves at the same depth.
    n = 32767
    vals = [rng.int(0, 10000) for _ in range(n)]
    left = [2 * i + 1 if 2 * i + 1 < n else -1 for i in range(n)]
    right = [2 * i + 2 if 2 * i + 2 < n else -1 for i in range(n)]
    return {'tree': to_list(vals, left, right)}


def chain_zigzag(rng):
    # A long left-leaning spine where every spine node also has a right leaf: 49000 nodes and about 24500 levels deep.
    spine = 24500
    n = 2 * spine
    vals = [rng.int(0, 10000) for _ in range(n)]
    left = [-1] * n
    right = [-1] * n
    for i in range(spine):
        node = 2 * i
        if i < spine - 1:
            left[node] = 2 * i + 2
        right[node] = node + 1
    return {'tree': to_list(vals, left, right)}
