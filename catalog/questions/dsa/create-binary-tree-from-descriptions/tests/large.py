"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10000


def _tree(rng, pick):
    # Node 0 is the root. Each new node goes into an empty slot that `pick` chooses, so the shape is valid.
    values = rng.sample(range(1, 100001), N)
    free = [(0, 1), (0, 0)]  # empty slots as (node index, is_left)
    descriptions = []
    for i in range(1, N):
        parent, is_left = free.pop(pick(rng, len(free)))
        descriptions.append([values[parent], values[i], is_left])
        free.append((i, 1))
        free.append((i, 0))
    rng.shuffle(descriptions)
    return {"descriptions": descriptions}


def deep_chain(rng):
    # Always the newest empty slot: one chain, each node the right child of the one before.
    return _tree(rng, lambda rng, count: count - 1)


def random_shape(rng):
    return _tree(rng, lambda rng, count: rng.int(0, count - 1))


def balanced_shape(rng):
    # Always the oldest empty slot: the tree fills level by level.
    return _tree(rng, lambda rng, count: 0)
