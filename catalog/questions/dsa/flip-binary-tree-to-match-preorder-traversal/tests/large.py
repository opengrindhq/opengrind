"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_tree(rng, n):
    # Node 0 is the root; each later node hangs off a random earlier node that still has an empty side.
    left = [-1] * n
    right = [-1] * n
    slots = [0]
    for k in range(1, n):
        i = rng.int(0, len(slots) - 1)
        p = slots[i]
        if left[p] == -1 and right[p] == -1:
            put_left = rng.int(0, 1) == 1
        else:
            put_left = left[p] == -1
        if put_left:
            left[p] = k
        else:
            right[p] = k
        if left[p] != -1 and right[p] != -1:
            slots[i] = slots[-1]
            slots.pop()
        slots.append(k)
    return left, right


def serialize(labels, left, right):
    # Level order, with None where a child is missing; trailing nones are dropped.
    out = [labels[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        k = queue[head]
        head += 1
        for child in (left[k], right[k]):
            if child == -1:
                out.append(None)
            else:
                out.append(labels[child])
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return out


def preorder(labels, left, right, flip):
    # The walk that results when the nodes marked in flip have their children swapped.
    out = []
    stack = [0]
    while stack:
        k = stack.pop()
        out.append(labels[k])
        first, second = (right[k], left[k]) if flip[k] else (left[k], right[k])
        if second != -1:
            stack.append(second)
        if first != -1:
            stack.append(first)
    return out


def random_case(rng):
    labels = list(range(1, N + 1))
    rng.shuffle(labels)
    left, right = random_tree(rng, N)
    return labels, left, right


def deep_right(rng):
    # A single chain of 100 nodes going right: the walk already matches the voyage.
    root = []
    for v in range(1, N + 1):
        root.append(v)
        if v < N:
            root.append(None)
    return {"root": root, "voyage": list(range(1, N + 1))}


def random_feasible(rng):
    # A random tree with random flips applied: some set of flips always makes the walk match.
    labels, left, right = random_case(rng)
    flip = [rng.int(0, 1) == 1 for _ in range(N)]
    return {"root": serialize(labels, left, right), "voyage": preorder(labels, left, right, flip)}


def random_impossible(rng):
    # The same kind of tree with a shuffled voyage, which usually cannot be reached by flips.
    labels, left, right = random_case(rng)
    voyage = list(range(1, N + 1))
    rng.shuffle(voyage)
    return {"root": serialize(labels, left, right), "voyage": voyage}
