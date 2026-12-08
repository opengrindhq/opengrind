"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

LEVELS = 13  # a full tree of 13 levels has 8,191 slots
SIZE = 2 ** LEVELS - 1


def complete_random(rng):
    # 10,000 nodes with no gaps: a complete tree of 14 levels, values from a small range so equal runs are common.
    return {"root": [rng.int(1, 3) for _ in range(10_000)]}


def all_same_complete(rng):
    # One value everywhere, so the whole tree is one univalue run.
    value = rng.int(-1000, 1000)
    return {"root": [value] * SIZE}


def ragged_random(rng):
    # Level order with gaps: each node that exists has each child with probability 17/20, at most 13 levels deep.
    arr = [rng.int(0, 2)]
    width = 1
    for _ in range(12):
        nxt = 0
        for _ in range(width):
            for _ in range(2):
                if rng.int(1, 20) <= 17:
                    arr.append(rng.int(0, 2))
                    nxt += 1
                else:
                    arr.append(None)
        width = nxt
        if width == 0:
            break
    while arr[-1] is None:
        arr.pop()
    return {"root": arr}
