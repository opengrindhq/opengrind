"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TOP = 1_000_000_000


def to_level_order(vals, lefts, rights):
    # Level order with None for each missing child, trailing gaps dropped. -1 marks no child.
    out = []
    queue = [0]
    head = 0
    while head < len(queue):
        idx = queue[head]
        head += 1
        if idx == -1:
            out.append(None)
        else:
            out.append(vals[idx])
            queue.append(lefts[idx])
            queue.append(rights[idx])
    while out and out[-1] is None:
        out.pop()
    return out


def random_bst(rng):
    # Random insertion order gives a tree of typical depth, about 20 for this many nodes.
    values = rng.sample(range(0, TOP + 1), 66_000)
    vals, lefts, rights = [], [], []
    for v in values:
        vals.append(v)
        lefts.append(-1)
        rights.append(-1)
        if len(vals) == 1:
            continue
        cur = 0
        while True:
            if v < vals[cur]:
                if lefts[cur] == -1:
                    lefts[cur] = len(vals) - 1
                    break
                cur = lefts[cur]
            else:
                if rights[cur] == -1:
                    rights[cur] = len(vals) - 1
                    break
                cur = rights[cur]
    return {"root": to_level_order(vals, lefts, rights), "key": rng.int(1, TOP)}


def chain_bst(rng):
    # Sorted values, each one the right child of the last: the deepest tree this size can be.
    values = sorted(rng.sample(range(0, TOP + 1), N))
    out = []
    for v in values:
        out.append(v)
        out.append(None)
    out.pop()
    return {"root": out, "key": rng.int(1, TOP)}


def balanced_bst(rng):
    # Sorted values laid out level by level, taking the middle of each range as the node.
    values = sorted(rng.sample(range(0, TOP + 1), N))
    out = []
    queue = [(0, N)]
    head = 0
    while head < len(queue):
        item = queue[head]
        head += 1
        if item is None:
            out.append(None)
            continue
        lo, hi = item
        mid = (lo + hi) // 2
        out.append(values[mid])
        queue.append((lo, mid) if lo < mid else None)
        queue.append((mid + 1, hi) if mid + 1 < hi else None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out, "key": rng.int(1, TOP)}
