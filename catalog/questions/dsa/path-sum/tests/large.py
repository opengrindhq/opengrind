"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are level order with null gaps, the same form the tests use for every tree. Expected outputs are
computed by the build, never written here."""

DEPTH = 5000
SLOTS = 16383  # heap positions for up to 14 levels; children of position p sit at 2p + 1 and 2p + 2


def deep_chain(rng):
    # A single left-leaning chain of 5000 nodes, all zero, so the target 0 is reached at the bottom.
    tree = [0]
    for _ in range(DEPTH - 1):
        tree.append(0)
        tree.append(None)
    tree.pop()
    return {"root": tree, "target_sum": 0}


def random_tree(rng):
    present = [False] * SLOTS
    values = [None] * SLOTS
    present[0] = True
    made = 1
    for p in range(SLOTS):
        if not present[p]:
            continue
        values[p] = rng.int(-1000, 1000)
        for c in (2 * p + 1, 2 * p + 2):
            if c < SLOTS and made < DEPTH and rng.int(0, 3) > 0:
                present[c] = True
                made += 1
    last = max(p for p in range(SLOTS) if present[p])
    tree = [values[p] if present[p] else None for p in range(last + 1)]
    return {"root": tree, "target_sum": rng.int(-1000, 1000)}
