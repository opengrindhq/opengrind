"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are level order with null gaps: each node in turn takes the next two entries as its children."""

NODES = 1000


def random_tree(rng):
    # A random tree of up to 1,000 nodes with small values, so many downward paths hit the target.
    out = [rng.int(-3, 3)]
    made = 1
    pending = 1
    while pending > 0:
        pending -= 1
        for _ in range(2):
            if made < NODES and rng.int(0, 2) > 0:
                out.append(rng.int(-3, 3))
                made += 1
                pending += 1
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return {"root": out, "target_sum": rng.int(-3, 3)}


def left_chain(rng):
    # A single left-leaning chain of 1,000 nodes with small values, so many downward paths hit the target.
    values = [rng.int(-3, 3) for _ in range(NODES)]
    out = [values[0]]
    for value in values[1:]:
        out.append(value)
        out.append(None)
    out.pop()
    return {"root": out, "target_sum": 0}


def full_tree(rng):
    # A complete tree of 1,000 nodes, filled level by level.
    return {"root": [rng.int(-3, 3) for _ in range(NODES)], "target_sum": 3}
