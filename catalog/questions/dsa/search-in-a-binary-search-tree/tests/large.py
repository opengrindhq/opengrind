"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5_000


def build(values):
    # Insert the values in the given order into a binary search tree, then write it in level order.
    val, left, right = [], [], []
    for v in values:
        val.append(v)
        left.append(-1)
        right.append(-1)
        new = len(val) - 1
        if new == 0:
            continue
        i = 0
        while True:
            if v < val[i]:
                if left[i] == -1:
                    left[i] = new
                    break
                i = left[i]
            else:
                if right[i] == -1:
                    right[i] = new
                    break
                i = right[i]
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        if i is None:
            out.append(None)
            continue
        out.append(val[i])
        queue.append(left[i] if left[i] != -1 else None)
        queue.append(right[i] if right[i] != -1 else None)
    while out and out[-1] is None:
        out.pop()
    return out


def random_bst(rng):
    seen, values = set(), []
    while len(values) < N:
        v = rng.int(1, 10_000_000)
        if v not in seen:
            seen.add(v)
            values.append(v)
    val = values[rng.int(0, N - 1)]
    return {"root": build(values), "val": val}


def odd_bst(rng):
    # Every value is odd, so an even search value is never in the tree.
    seen, values = set(), []
    while len(values) < N:
        v = 2 * rng.int(0, 4_999_999) + 1
        if v not in seen:
            seen.add(v)
            values.append(v)
    return {"root": build(values), "val": 2 * rng.int(1, 4_999_999)}


def chain_bst(rng):
    # A right-leaning chain of 1, 2, ..., 5,000, and a value somewhere along it.
    values = list(range(1, N + 1))
    return {"root": build(values), "val": rng.int(1, N)}
