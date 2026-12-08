"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LIMIT = 1_000_000
COUNT = 100_000


def deep_chain(rng):
    # A right-leaning chain: as deep as it is long, so the walk must not recurse.
    values = sorted(rng.sample(list(range(1, LIMIT + 1)), COUNT))
    root = []
    for i, value in enumerate(values):
        root.append(value)
        if i < len(values) - 1:
            root.append(None)
    queries = [rng.int(1, LIMIT) for _ in range(COUNT)]
    return {"root": root, "queries": queries}


def random_bst(rng):
    # Values inserted in random order give a tree of typical depth.
    keys = rng.sample(list(range(1, LIMIT + 1)), COUNT)
    vals = [keys[0]]
    left = [-1]
    right = [-1]
    for key in keys[1:]:
        node = 0
        while True:
            if key < vals[node]:
                if left[node] == -1:
                    vals.append(key)
                    left.append(-1)
                    right.append(-1)
                    left[node] = len(vals) - 1
                    break
                node = left[node]
            else:
                if right[node] == -1:
                    vals.append(key)
                    left.append(-1)
                    right.append(-1)
                    right[node] = len(vals) - 1
                    break
                node = right[node]
    # Level order with None for each missing child, trailing gaps dropped.
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        if node == -1:
            out.append(None)
        else:
            out.append(vals[node])
            queue.append(left[node])
            queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    queries = [rng.int(1, LIMIT) for _ in range(COUNT)]
    return {"root": out, "queries": queries}
