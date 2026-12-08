"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_NODES = 100
SLOTS = 127  # heap positions for a tree at most six levels deep


def _to_level_order(slots):
    # Serialise a heap-positioned tree the way the tests store trees: each present node lists its two
    # children (null when missing), in level order, with trailing nulls dropped.
    out = [slots[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        i = queue[head]
        head += 1
        for child in (2 * i + 1, 2 * i + 2):
            value = slots[child] if child < len(slots) else None
            out.append(value)
            if value is not None:
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    slots = [None] * SLOTS
    slots[0] = rng.int(-100, 100)
    count = 1
    for i in range(SLOTS):
        if slots[i] is None:
            continue
        for child in (2 * i + 1, 2 * i + 2):
            if child < SLOTS and count < MAX_NODES and rng.int(0, 3) > 0:
                slots[child] = rng.int(-100, 100)
                count += 1
    # Top up to the full size so the test really is at the limit.
    for i in range(SLOTS):
        if slots[i] is None:
            continue
        for child in (2 * i + 1, 2 * i + 2):
            if child < SLOTS and slots[child] is None and count < MAX_NODES:
                slots[child] = rng.int(-100, 100)
                count += 1
    return {"root": _to_level_order(slots)}
