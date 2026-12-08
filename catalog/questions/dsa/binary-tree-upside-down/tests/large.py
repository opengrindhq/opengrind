"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree is written the usual way: the root first, then the two children of each present node in order,
with null for a missing child, and trailing nulls dropped."""


def spine_ten(rng):
    # Six nodes down the left side, with a leaf on the right of four of them: ten nodes in all.
    flags = [1, 1, 1, 1, 0]
    rng.shuffle(flags)
    entries = {0: rng.int(0, 10)}
    pos = 0
    for i in range(5):
        if flags[i] == 1:
            entries[2 * pos + 2] = rng.int(0, 10)
        pos = 2 * pos + 1
        entries[pos] = rng.int(0, 10)
    out = [entries[0]]
    queue = [0]
    i = 0
    while i < len(queue):
        p = queue[i]
        i += 1
        for c in (2 * p + 1, 2 * p + 2):
            if c in entries:
                out.append(entries[c])
                queue.append(c)
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return {"root": out}


def shuffled_eight(rng):
    # A left side of five nodes, with three leaves on the right, in a shuffled order.
    flags = [1, 1, 1, 0]
    rng.shuffle(flags)
    entries = {0: rng.int(0, 10)}
    pos = 0
    for i in range(4):
        if flags[i] == 1:
            entries[2 * pos + 2] = rng.int(0, 10)
        pos = 2 * pos + 1
        entries[pos] = rng.int(0, 10)
    out = [entries[0]]
    queue = [0]
    i = 0
    while i < len(queue):
        p = queue[i]
        i += 1
        for c in (2 * p + 1, 2 * p + 2):
            if c in entries:
                out.append(entries[c])
                queue.append(c)
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return {"root": out}
