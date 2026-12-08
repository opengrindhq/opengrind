# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def deep_chain(rng):
    # One path of 100,000 nodes, values falling with depth, so every node is stable.
    values = [1_000_000_000 - i * 10_000 - rng.int(0, 9_999) for i in range(N)]
    parent = [-1] + [i - 1 for i in range(1, N)]
    return {"values": values, "parent": parent}


def random_tree(rng):
    # Each parent has a smaller index, and values fall with the index, so descendants are always smaller.
    values = [1_000_000_000 - i * 10_000 - rng.int(0, 9_999) for i in range(N)]
    parent = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    return {"values": values, "parent": parent}


def star_wide(rng):
    # The root holds the largest value, so it is stable above every leaf.
    values = [1_000_000_000] + [rng.int(-1_000_000_000, 999_999_999) for _ in range(N - 1)]
    parent = [-1] + [0] * (N - 1)
    return {"values": values, "parent": parent}
