"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 3000


def random_tree(rng):
    # Distinct random values across the whole range, in random positions.
    return {"arr": rng.sample(list(range(1, 100_001)), N)}


def descending_tree(rng):
    # Values fall from the top of the range; the largest value sits at the root.
    return {"arr": [100_000 - 3 * i for i in range(N)]}


def ascending_tree(rng):
    # Values rise by index, so the tree's shape and its sorted order disagree almost everywhere.
    return {"arr": [1 + 33 * i for i in range(N)]}
