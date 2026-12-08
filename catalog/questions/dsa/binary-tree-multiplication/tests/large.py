# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Trees are in level order: None marks a missing child, and trailing Nones are left out.


def full_tree(rng):
    # A perfect tree with 16 levels: every position is filled, so every node has a mirror.
    return {'root': [rng.int(0, 10000) for _ in range(65535)]}


def long_arms(rng):
    # Two chains of 49,999 nodes hang off the root, one to the left and one to the right.
    arms = 49999
    arr = [rng.int(0, 10000)]
    arr.append(rng.int(0, 10000))
    arr.append(rng.int(0, 10000))
    for _ in range(arms - 1):
        arr += [rng.int(0, 10000), None, None, rng.int(0, 10000)]
    return {'root': arr}


def random_mirror(rng):
    # Each level is filled at random, mirrored across the root, so the shape is always symmetric.
    prev = [rng.int(0, 10000)]
    arr = [prev[0]]
    for d in range(1, 16):
        n = 2 ** d
        cur = [None] * n
        for j in range(n // 2):
            if prev[j // 2] is not None and rng.int(0, 3) > 0:
                cur[j] = rng.int(0, 10000)
                cur[n - 1 - j] = rng.int(0, 10000)
        for p in range(len(prev)):
            if prev[p] is not None:
                arr += [cur[2 * p], cur[2 * p + 1]]
        prev = cur
    while arr and arr[-1] is None:
        arr.pop()
    return {'root': arr}
