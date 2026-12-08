"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are level-order lists, with None for a missing child."""

N = 10000
CHAIN = 300


def full_tree(rng):
    # Every slot filled, so the tree is complete and about 14 levels deep.
    values = []
    for _ in range(N):
        values.append(rng.int(-1000, 1000))
    return {"root": values}


def random_tree(rng):
    # Roughly a third of the slots are missing, so the shape is ragged.
    values = []
    for i in range(N):
        if i > 0 and rng.int(0, 2) == 0:
            values.append(None)
        else:
            values.append(rng.int(-1000, 1000))
    return {"root": values}


def value_limits_tree(rng):
    # Alternates the smallest and largest allowed values across a complete tree.
    values = []
    for i in range(N):
        values.append(-1000 if i % 2 == 0 else 1000)
    return {"root": values}


def right_chain(rng):
    # A straight chain of 300 nodes going right, one value per level.
    values = []
    for i in range(CHAIN):
        values.append(i + 1)
        if i < CHAIN - 1:
            values.append(None)
    return {"root": values}


def heavy_chain(rng):
    # 10,000 nodes of value 1000 in one right-going chain: the answer is far past 32 bits.
    values = []
    for i in range(N):
        values.append(1000)
        if i < N - 1:
            values.append(None)
    return {"root": values}
