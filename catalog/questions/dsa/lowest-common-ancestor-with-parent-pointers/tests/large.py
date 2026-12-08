"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def _labels(rng):
    perm = list(range(N))
    rng.shuffle(perm)
    return perm


def long_chain(rng):
    # perm[i] is the node at depth i on one long path.
    perm = _labels(rng)
    parent = [-1] * N
    for i in range(1, N):
        parent[perm[i]] = perm[i - 1]
    return {"parent": parent, "p": perm[N - 1], "q": perm[N // 2]}


def two_long_arms(rng):
    # A stem of 40000 nodes, then two arms hanging from its last node: 35000 and 25000 nodes long.
    perm = _labels(rng)
    stem, arm_a = 40_000, 35_000
    parent = [-1] * N
    for i in range(1, stem):
        parent[perm[i]] = perm[i - 1]
    fork = perm[stem - 1]
    prev = fork
    for i in range(stem, stem + arm_a):
        parent[perm[i]] = prev
        prev = perm[i]
    end_a = prev
    prev = fork
    for i in range(stem + arm_a, N):
        parent[perm[i]] = prev
        prev = perm[i]
    return {"parent": parent, "p": end_a, "q": prev}


def large_balanced(rng):
    # Position i in a full binary tree has its parent at (i - 1) // 2; perm gives each position a shuffled label.
    perm = _labels(rng)
    parent = [-1] * N
    for i in range(1, N):
        parent[perm[i]] = perm[(i - 1) // 2]
    # Two positions in the deepest full level, from opposite halves of the left subtree.
    return {"parent": parent, "p": perm[rng.int(65_535, 73_726)], "q": perm[rng.int(73_727, 81_918)]}
