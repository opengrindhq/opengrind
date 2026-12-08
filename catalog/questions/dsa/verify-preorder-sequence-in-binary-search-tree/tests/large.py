"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_valid(rng):
    # Insert the values in random order into a search tree, then list it in preorder: always a valid answer.
    values = rng.sample(list(range(1, N + 1)), N)
    return {"preorder": tree_preorder(values)}


def random_swapped(rng):
    # The same kind of listing with two neighbours swapped, which usually breaks it.
    listing = tree_preorder(rng.sample(list(range(1, N + 1)), N))
    i = rng.int(1, N - 2)
    listing[i], listing[i + 1] = listing[i + 1], listing[i]
    return {"preorder": listing}


def increasing(rng):
    return {"preorder": list(range(1, N + 1))}


def decreasing(rng):
    return {"preorder": list(range(N, 0, -1))}


def balanced(rng):
    # Values 1 to N in sorted order, each middle value first: a balanced tree listed in preorder.
    values = list(range(1, N + 1))
    out = []
    stack = [(0, N - 1)]
    while stack:
        lo, hi = stack.pop()
        if lo > hi:
            continue
        mid = (lo + hi) // 2
        out.append(values[mid])
        stack.append((mid + 1, hi))
        stack.append((lo, mid - 1))
    return {"preorder": out}


def tree_preorder(values):
    # Build a search tree by inserting the values one by one, then list it in preorder without recursion.
    left = {}
    right = {}
    root = values[0]
    for v in values[1:]:
        node = root
        while True:
            if v < node:
                if node in left:
                    node = left[node]
                else:
                    left[node] = v
                    break
            else:
                if node in right:
                    node = right[node]
                else:
                    right[node] = v
                    break
    out = []
    stack = [root]
    while stack:
        node = stack.pop()
        out.append(node)
        if node in right:
            stack.append(right[node])
        if node in left:
            stack.append(left[node])
    return out
