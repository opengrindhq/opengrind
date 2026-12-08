"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

VALUE_LIMIT = 1_000_000  # node values are distinct integers from 1 to this
N = 10_000


def _complete(rng):
    return rng.sample(range(1, VALUE_LIMIT + 1), N)


def complete_middle(rng):
    vals = _complete(rng)
    return {"original": vals, "cloned": list(vals), "target": "original[" + str(rng.int(1, N - 2)) + "]"}


def complete_last(rng):
    vals = _complete(rng)
    return {"original": vals, "cloned": list(vals), "target": "original[" + str(N - 1) + "]"}


def zigzag_deep(rng):
    # A path of 13 nodes; each step goes to the left or the right child at random. Each node's two child
    # slots follow it in the level-order list, so the path's next node sits in one of the two slots.
    vals = rng.sample(range(1, VALUE_LIMIT + 1), 13)
    tree = [vals[0]]
    target = 0
    for depth in range(12):
        side = rng.int(0, 1)
        target = len(tree) + side
        slots = [None, None]
        slots[side] = vals[depth + 1]
        tree.extend(slots)
    while tree[-1] is None:
        tree.pop()
    return {"original": tree, "cloned": list(tree), "target": "original[" + str(target) + "]"}
