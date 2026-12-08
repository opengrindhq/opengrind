"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

TOTAL = 1_000
POOL = 1_200
VALUE_TOP = 1_000_000


def random_cycles(rng):
    # Start with one loop, then keep adding short loops that begin at a number already used, until the
    # arrows number TOTAL. Every loop is balanced, so dropping one arrow leaves exactly one way in and out.
    pool = rng.sample(range(0, VALUE_TOP), POOL)
    touched = [pool[0]]
    fresh = 1
    arrows = []
    while len(arrows) < TOTAL:
        left = TOTAL - len(arrows)
        length = left if left <= 7 else rng.int(2, 6)
        if left > 7 and left - length == 1:
            length += 1
        anchor = touched[rng.int(0, len(touched) - 1)]
        cycle = [anchor] + pool[fresh:fresh + length - 1]
        fresh += length - 1
        touched.extend(cycle[1:])
        for i in range(length):
            arrows.append([cycle[i], cycle[(i + 1) % length]])
    arrows.pop(rng.int(0, len(arrows) - 1))
    rng.shuffle(arrows)
    return {"pairs": arrows}


def long_chain(rng):
    # One line of numbers, so each pair starts where the last one ended, listed in a shuffled order.
    nodes = rng.sample(range(0, VALUE_TOP), TOTAL + 1)
    pairs = [[nodes[i], nodes[i + 1]] for i in range(TOTAL)]
    rng.shuffle(pairs)
    return {"pairs": pairs}


def long_descending(rng):
    # The same kind of line, but listed from its far end back to the start.
    nodes = rng.sample(range(0, VALUE_TOP), TOTAL + 1)
    pairs = [[nodes[i + 1], nodes[i]] for i in range(TOTAL - 1, -1, -1)]
    return {"pairs": pairs}
