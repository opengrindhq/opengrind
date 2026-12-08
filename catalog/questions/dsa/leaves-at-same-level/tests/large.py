# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.


def perfect_tree(rng):
    # A full binary tree of 65,535 nodes stored in heap order, so every leaf is on the bottom level.
    n = 65535
    vals = [rng.int(0, 10000) for _ in range(n)]
    tokens = [vals[0]]
    for k in range(n):
        for c in (2 * k + 1, 2 * k + 2):
            tokens.append(vals[c] if c < n else -1)
    return {"values": tokens}


def long_chain(rng):
    # 99,999 nodes in a single line, each with only a left child.
    n = 99999
    vals = [rng.int(0, 10000) for _ in range(n)]
    tokens = [vals[0]]
    for k in range(n):
        tokens.append(vals[k + 1] if k + 1 < n else -1)
        tokens.append(-1)
    return {"values": tokens}


def random_shape(rng):
    # Each real node tries to get two children at random, up to 99,999 real nodes in all.
    nodes = 99999
    tokens = [rng.int(0, 10000)]
    made = 1
    k = 0
    while k < made:
        for _ in range(2):
            if made < nodes and rng.int(0, 3) != 0:
                tokens.append(rng.int(0, 10000))
                made += 1
            else:
                tokens.append(-1)
        k += 1
    return {"values": tokens}
