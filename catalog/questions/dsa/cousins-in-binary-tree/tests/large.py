"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _level_order(values):
    # Every node that exists lists its two children, with null for a missing one; trailing nulls are dropped.
    n = len(values)
    out = [values[0]]
    for i in range(n):
        for child in (2 * i + 1, 2 * i + 2):
            out.append(values[child] if child < n else None)
    while out and out[-1] is None:
        out.pop()
    return out


def heap_of_hundred(rng):
    # Nodes 63 to 99 are the bottom level, depth 6. Two different bottom-level nodes are picked.
    values = rng.sample(list(range(1, N + 1)), N)
    i = rng.int(63, 99)
    j = rng.int(63, 99)
    while j == i:
        j = rng.int(63, 99)
    return {"root": _level_order(values), "x": values[i], "y": values[j]}


def chain_of_hundred(rng):
    # Each node has only a right child, so the chain is 100 nodes deep and every node is at its own depth.
    out = []
    for k in range(1, N + 1):
        out.append(k)
        if k < N:
            out.append(None)
    x = rng.int(1, N)
    y = rng.int(1, N)
    while y == x:
        y = rng.int(1, N)
    return {"root": out, "x": x, "y": y}
