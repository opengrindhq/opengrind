"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000
TOP = 1_000_000_000


def _values(rng):
    return sorted(rng.sample(range(0, TOP + 1), N))


def _balanced(vals):
    # Lay the tree out level by level, with None for each missing child.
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


def balanced_large(rng):
    return {"root": _balanced(_values(rng)), "target": rng.int(-TOP, TOP)}


def right_chain_large(rng):
    # Each node's right child is the next value up, so the tree leans right.
    asc = _values(rng)
    out = []
    for i, v in enumerate(asc):
        out.append(v)
        if i < len(asc) - 1:
            out.append(None)
    return {"root": out, "target": rng.int(-TOP, TOP)}


def left_chain_large(rng):
    # Each node's left child is the next value down, so the tree leans left.
    desc = list(reversed(_values(rng)))
    out = [desc[0]]
    for v in desc[1:]:
        out.append(v)
        out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out, "target": TOP}
