"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree is written level by level: every node that exists adds its two child slots in order, with null for a
missing child, and trailing nulls are dropped."""

N = 3000


def _grow(rng, chance):
    # Each existing node gets two child slots; each slot holds a child with the given chance, up to N nodes.
    out = [rng.int(-100, 100)]
    alive = 1
    made = 1
    done = 0
    while done < alive:
        done += 1
        for _ in range(2):
            if made < N and rng.int(0, 99) < chance:
                out.append(rng.int(-100, 100))
                alive += 1
                made += 1
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # About a 70% chance per child slot: a ragged tree with gaps and some long branches.
    return {"root": _grow(rng, 70)}


def bushy_tree(rng):
    # Nearly every child slot is filled: a wide tree with few gaps.
    return {"root": _grow(rng, 95)}


def deep_comb(rng):
    # A complete tree of ten levels (1023 nodes), then a chain of 1977 left children below its leftmost leaf.
    out = [rng.int(-100, 100) for _ in range(1023)]
    chain = [rng.int(-100, 100) for _ in range(1977)]
    out += [chain[0], None]
    for _ in range(511):
        out += [None, None]
    for k in range(1, 1977):
        out += [chain[k], None]
    out += [None, None]
    while out[-1] is None:
        out.pop()
    return {"root": out}


def right_spine_pairs(rng):
    # A right spine of 1500 nodes, each with an extra left leaf, so every row below the root holds two
    # neighbouring nodes. Unshifted positions double on each row and reach far past 2^53.
    k = 1499
    out = [rng.int(-100, 100), rng.int(-100, 100), rng.int(-100, 100)]
    for _ in range(k - 1):
        out += [None, None, rng.int(-100, 100), rng.int(-100, 100)]
    out += [None, None, None, None]
    while out[-1] is None:
        out.pop()
    return {"root": out}
