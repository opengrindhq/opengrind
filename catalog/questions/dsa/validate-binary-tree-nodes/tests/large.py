"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000


def _heap_shaped(rng):
    # Position p has children at 2p + 1 and 2p + 2, with the node numbers shuffled: a balanced tree.
    order = list(range(N))
    rng.shuffle(order)
    left = [-1] * N
    right = [-1] * N
    for p in range(N):
        if 2 * p + 1 < N:
            left[order[p]] = order[2 * p + 1]
        if 2 * p + 2 < N:
            right[order[p]] = order[2 * p + 2]
    return left, right


def shuffled_heap_tree(rng):
    left, right = _heap_shaped(rng)
    return {"n": N, "left_child": left, "right_child": right}


def heap_tree_two_parents(rng):
    # The node at position 2 also hangs off the last position, so it has two parents.
    order = list(range(N))
    rng.shuffle(order)
    left = [-1] * N
    right = [-1] * N
    for p in range(N):
        if 2 * p + 1 < N:
            left[order[p]] = order[2 * p + 1]
        if 2 * p + 2 < N:
            right[order[p]] = order[2 * p + 2]
    # A leaf has no left child, so this gives order[2] a second parent without orphaning anyone.
    left[order[N - 1]] = order[2]
    return {"n": N, "left_child": left, "right_child": right}


def long_chain(rng):
    order = list(range(N))
    rng.shuffle(order)
    left = [-1] * N
    for p in range(N - 1):
        left[order[p]] = order[p + 1]
    right = [-1] * N
    return {"n": N, "left_child": left, "right_child": right}


def all_detached(rng):
    return {"n": N, "left_child": [-1] * N, "right_child": [-1] * N}
