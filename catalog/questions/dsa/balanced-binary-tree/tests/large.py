"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_NODES = 5000
LIMIT = 10_000


def _serialize(values, left, right, root=0):
    # Level order, each present node listing its two children (null when missing), trailing nulls dropped.
    out = [values[root]]
    queue = [root]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (left[node], right[node]):
            if child == -1:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def _heap_shape(count):
    # Nodes numbered level by level: the children of node i are 2i+1 and 2i+2 when they exist.
    left = [2 * i + 1 if 2 * i + 1 < count else -1 for i in range(count)]
    right = [2 * i + 2 if 2 * i + 2 < count else -1 for i in range(count)]
    return left, right


def _thin_tree(h, left, right):
    # The thinnest balanced tree of height h: at every node the two sides differ by exactly one level.
    # Appends its nodes to left and right, and returns the index of its root (-1 when h is zero).
    if h <= 0:
        return -1
    node = len(left)
    left.append(-1)
    right.append(-1)
    left[node] = _thin_tree(h - 1, left, right)
    right[node] = _thin_tree(h - 2, left, right)
    return node


def _fault_spine(k):
    # Balanced everywhere except one node, k levels down. Every spine node above it has a thin tree on
    # its right one level shorter than its left, so only the bottom node fails (its left side is two
    # levels taller than its empty right side).
    left, right = [], []
    bad = len(left)
    left.append(-1)
    right.append(-1)
    left[bad] = _thin_tree(2, left, right)
    child, height = bad, 3
    for _ in range(k):
        parent = len(left)
        left.append(-1)
        right.append(-1)
        left[parent] = child
        right[parent] = _thin_tree(height - 1, left, right)
        child, height = parent, height + 1
    return left, right, child


def _fault(k, rng):
    left, right, root = _fault_spine(k)
    values = [rng.int(-LIMIT, LIMIT) for _ in range(len(left))]
    return {"root": _serialize(values, left, right, root)}


def deep_chain(rng):
    # A chain of five thousand nodes, each the left child of the one above: far off balance.
    values = [rng.int(-LIMIT, LIMIT) for _ in range(MAX_NODES)]
    left = [i + 1 if i + 1 < MAX_NODES else -1 for i in range(MAX_NODES)]
    right = [-1] * MAX_NODES
    return {"root": _serialize(values, left, right)}


def random_tree(rng):
    # Each new node hangs under a random earlier node that still has a free side.
    values = [rng.int(-LIMIT, LIMIT) for _ in range(MAX_NODES)]
    left = [-1] * MAX_NODES
    right = [-1] * MAX_NODES
    open_parents = [0]
    for i in range(1, MAX_NODES):
        k = rng.int(0, len(open_parents) - 1)
        parent = open_parents[k]
        if left[parent] == -1:
            left[parent] = i
        else:
            right[parent] = i
            open_parents[k] = open_parents[-1]
            open_parents.pop()
        open_parents.append(i)
    return {"root": _serialize(values, left, right)}


def complete_max(rng):
    # A perfect tree of 4095 nodes, twelve levels deep: balanced everywhere.
    count = 4095
    values = [rng.int(-LIMIT, LIMIT) for _ in range(count)]
    left, right = _heap_shape(count)
    return {"root": _serialize(values, left, right)}


def complete_5000(rng):
    # Five thousand nodes filled level by level: the widest tree the limit allows, balanced everywhere.
    values = [rng.int(-LIMIT, LIMIT) for _ in range(MAX_NODES)]
    left, right = _heap_shape(MAX_NODES)
    return {"root": _serialize(values, left, right)}


def fibonacci_tree(rng):
    # The thinnest tree of height fifteen: deep, balanced at every node, and about 1600 nodes.
    left, right = [], []
    root = _thin_tree(15, left, right)
    values = [rng.int(-LIMIT, LIMIT) for _ in range(len(left))]
    return {"root": _serialize(values, left, right, root)}


def fault_small(rng):
    # Thirty-two nodes; the only unbalanced node is four levels down.
    return _fault(4, rng)


def fault_deep(rng):
    # About four thousand nodes; the only unbalanced node is fourteen levels down.
    return _fault(14, rng)
