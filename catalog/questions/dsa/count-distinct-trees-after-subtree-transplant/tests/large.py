# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
N = 60


def random_pair(rng):
    first = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    second = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    return {"first_parent": first, "second_parent": second}


def chain_pair(rng):
    # Tree 1 is one long chain, so it has a single leaf at the bottom.
    first = [-1] + list(range(0, N - 1))
    second = [-1] + [rng.int(max(0, i - 3), i - 1) for i in range(1, N)]
    return {"first_parent": first, "second_parent": second}


def balanced_star(rng):
    # Tree 1 is a full binary tree; tree 2 is a star, so most grafts are the same leaf.
    first = [-1] + [(i - 1) // 2 for i in range(1, N)]
    second = [-1] + [0] * (N - 1)
    return {"first_parent": first, "second_parent": second}
