"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000
LIMIT = 100_000


def _level_order(values):
    # values sorted ascending; build a balanced tree, then write it level by level. A node that is present
    # gives two slots (its children, or null); a null gives no slots, and trailing nulls are dropped.
    def build(lo, hi):
        if lo > hi:
            return None
        mid = (lo + hi) // 2
        return [values[mid], build(lo, mid - 1), build(mid + 1, hi)]

    out = []
    queue = [build(0, len(values) - 1)]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        if node is None:
            out.append(None)
        else:
            out.append(node[0])
            queue.append(node[1])
            queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def balanced_random(rng):
    values = sorted(rng.sample(range(-LIMIT, LIMIT + 1), N))
    return {"root": _level_order(values), "key": values[rng.int(0, N - 1)]}


def balanced_limits(rng):
    # Both ends of the value range are in the tree, and the key is the largest value.
    values = sorted(rng.sample(range(-LIMIT + 1, LIMIT), N - 2) + [-LIMIT, LIMIT])
    return {"root": _level_order(values), "key": LIMIT}


def balanced_absent(rng):
    # Only even values are in the tree, and the key is odd, so nothing is removed.
    values = sorted(2 * v for v in rng.sample(range(-40_000, 40_001), N))
    return {"root": _level_order(values), "key": 2 * rng.int(-40_000, 40_000) + 1}
