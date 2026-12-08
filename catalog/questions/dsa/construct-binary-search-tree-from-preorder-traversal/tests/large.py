"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _insert_all(values):
    # A binary search tree as [value, left, right] lists, built by inserting the values in the given order.
    root = None
    for v in values:
        if root is None:
            root = [v, None, None]
            continue
        cur = root
        while True:
            side = 1 if v < cur[0] else 2
            if cur[side] is None:
                cur[side] = [v, None, None]
                break
            cur = cur[side]
    return root


def _preorder(root):
    out = []
    stack = [root] if root is not None else []
    while stack:
        node = stack.pop()
        out.append(node[0])
        if node[2] is not None:
            stack.append(node[2])
        if node[1] is not None:
            stack.append(node[1])
    return out


def random_tree(rng):
    # 100 distinct values inserted in a random order give a random tree; its preorder is the input.
    values = rng.sample(range(1, 1001), 100)
    return {"preorder": _preorder(_insert_all(values))}


def descending_chain(rng):
    # Every node has only a left child: the deepest possible tree at this size.
    return {"preorder": [1000 - i for i in range(100)]}


def ascending_chain(rng):
    # Every node has only a right child, spaced out so the values stay distinct and within 1000.
    return {"preorder": [1 + 10 * i for i in range(100)]}
