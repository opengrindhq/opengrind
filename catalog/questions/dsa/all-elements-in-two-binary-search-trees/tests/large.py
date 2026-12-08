"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 5000


def _balanced(vals):
    # vals are sorted and distinct. Lay the tree out level by level, with None for each missing child.
    out, queue, head = [], [(0, len(vals))], 0
    while head < len(queue):
        lo, hi = queue[head]
        head += 1
        if lo >= hi:
            out.append(None)
            continue
        mid = (lo + hi) // 2
        out.append(vals[mid])
        queue.append((lo, mid))
        queue.append((mid + 1, hi))
    while out and out[-1] is None:
        out.pop()
    return out


def _right_chain(asc):
    # Each node's right child is the next value up, so the tree leans right.
    out = []
    for i, v in enumerate(asc):
        out.append(v)
        if i < len(asc) - 1:
            out.append(None)
    return out


def _left_chain(desc):
    # Each node's left child is the next value down, so the tree leans left.
    out = [desc[0]]
    for v in desc[1:]:
        out += [v, None]
    while out and out[-1] is None:
        out.pop()
    return out


def balanced_pair(rng):
    a = sorted(rng.sample(range(-100000, 100001), N))
    b = sorted(rng.sample(range(-100000, 100001), N))
    return {"root1": _balanced(a), "root2": _balanced(b)}


def chains(rng):
    a = sorted(rng.sample(range(-100000, 100001), N))
    b = sorted(rng.sample(range(-100000, 100001), N), reverse=True)
    return {"root1": _right_chain(a), "root2": _left_chain(b)}
