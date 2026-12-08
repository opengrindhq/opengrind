"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are level order with null gaps, the same form the tests use for every tree. Expected outputs are
computed by the build, never written here."""

LIMIT = 100
SLOTS = 255  # heap positions for up to 8 levels; children of position p sit at 2p + 1 and 2p + 2


def random_tree(rng):
    # Grows to exactly 100 nodes by attaching each new node to a random free child slot.
    present = [False] * SLOTS
    values = [None] * SLOTS
    present[0] = True
    values[0] = rng.int(-100, 100)
    free = [1, 2]
    made = 1
    while made < LIMIT:
        i = rng.int(0, len(free) - 1)
        p = free[i]
        free[i] = free[-1]
        free.pop()
        present[p] = True
        values[p] = rng.int(-100, 100)
        made += 1
        for c in (2 * p + 1, 2 * p + 2):
            if c < SLOTS:
                free.append(c)
    last = max(p for p in range(SLOTS) if present[p])
    return {"root": [values[p] if present[p] else None for p in range(last + 1)]}


def skewed_chain(rng):
    # A single left-leaning chain of 100 nodes with random values.
    values = [rng.int(-100, 100) for _ in range(LIMIT)]
    tree = [values[0]]
    for v in values[1:]:
        tree.append(v)
        tree.append(None)
    tree.pop()
    return {"root": tree}
