"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 3000
NONE = -1


def _lists(left, right, values):
    # The preorder and inorder lists of the tree in which node i holds values[i] and has children left[i]
    # and right[i]; node 0 is the root and NONE means no child.
    preorder = []
    stack = [0]
    while stack:
        node = stack.pop()
        preorder.append(values[node])
        if right[node] != NONE:
            stack.append(right[node])
        if left[node] != NONE:
            stack.append(left[node])
    inorder = []
    stack = []
    node = 0
    while stack or node != NONE:
        while node != NONE:
            stack.append(node)
            node = left[node]
        node = stack.pop()
        inorder.append(values[node])
        node = right[node]
    return {"preorder": preorder, "inorder": inorder}


def _distinct_values(rng):
    return rng.sample(list(range(-3000, 3001)), N)


def large_random(rng):
    # Each new node goes into a random free child slot, so the shape is a random tree of 3,000 nodes.
    left = [NONE] * N
    right = [NONE] * N
    slots = [(0, 0), (0, 1)]
    for child in range(1, N):
        k = rng.int(0, len(slots) - 1)
        parent, side = slots[k]
        slots[k] = slots[-1]
        slots.pop()
        if side == 0:
            left[parent] = child
        else:
            right[parent] = child
        slots.append((child, 0))
        slots.append((child, 1))
    return _lists(left, right, _distinct_values(rng))


def large_left_chain(rng):
    # Every node has only a left child: the deepest possible tree of this size, all on one side.
    left = [i + 1 if i + 1 < N else NONE for i in range(N)]
    right = [NONE] * N
    return _lists(left, right, _distinct_values(rng))


def large_zigzag(rng):
    # The chain turns left and right in turn, so every node is one level deeper than the last.
    left = [NONE] * N
    right = [NONE] * N
    for i in range(N - 1):
        if i % 2 == 0:
            left[i] = i + 1
        else:
            right[i] = i + 1
    return _lists(left, right, _distinct_values(rng))
