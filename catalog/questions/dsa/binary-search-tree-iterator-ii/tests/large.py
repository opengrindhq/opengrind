"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def random_balanced(rng):
    n = 100000
    values = sorted(rng.sample(list(range(1000001)), n))
    # Heap positions 1..n form a complete tree. Filling them in order gives a level-order array.
    order = []
    stack = []
    i = 1
    while stack or i <= n:
        while i <= n:
            stack.append(i)
            i = 2 * i
        i = stack.pop()
        order.append(i)
        i = 2 * i + 1
    tree = [0] * n
    for k, pos in enumerate(order):
        tree[pos - 1] = values[k]
    calls = ["BSTIterator"]
    inputs = [[tree]]
    pos = -1
    for _ in range(30000):
        choice = rng.int(0, 3)
        if choice == 0 and pos + 1 < n:
            pos += 1
            calls.append("next")
        elif choice == 1 and pos >= 1:
            pos -= 1
            calls.append("prev")
        elif choice == 2:
            calls.append("has_next")
        else:
            calls.append("has_prev")
        inputs.append([])
    return {"calls": calls, "inputs": inputs}


def deep_chain(rng):
    n = 100000
    values = sorted(rng.sample(list(range(1000001)), n))
    # Every node has only a right child, so each level lists an empty left slot first.
    tree = [values[0]]
    for v in values[1:]:
        tree.append(None)
        tree.append(v)
    calls = ["BSTIterator"] + ["next"] * 50000 + ["prev"] * 1000 + ["has_prev"] * 500
    return {"calls": calls, "inputs": [[tree]] + [[] for _ in range(len(calls) - 1)]}
