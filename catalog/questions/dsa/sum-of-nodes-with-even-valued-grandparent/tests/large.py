"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_tree(rng):
    # Level-order list with gaps. Each node that is written gets two child slots, and each slot is
    # filled with a node or left as a gap at random, until the tree holds 10,000 nodes.
    out = [rng.int(1, 100)]
    count = 1
    cur = 0
    while cur < len(out) and count < 10_000:
        if out[cur] is None:
            cur += 1
            continue
        for _ in range(2):
            if count < 10_000 and rng.int(0, 2) > 0:
                out.append(rng.int(1, 100))
                count += 1
            else:
                out.append(None)
        cur += 1
    return {"root": out}


def long_chain(rng):
    # Each node has one child, on the left, so the tree is 10,000 levels deep.
    out = [rng.int(1, 100)]
    for _ in range(9_999):
        out.append(rng.int(1, 100))
        out.append(None)
    return {"root": out}


def full_hundreds(rng):
    # A complete tree of 10,000 nodes, every value at the limit.
    out = [100]
    count = 1
    cur = 0
    while cur < len(out) and count < 10_000:
        for _ in range(2):
            if count < 10_000:
                out.append(100)
                count += 1
            else:
                out.append(None)
        cur += 1
    return {"root": out}
