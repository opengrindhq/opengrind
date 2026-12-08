# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def deep_chain(rng):
    # One path of 100,000 nodes with distinct values, so every node is special.
    vals = list(range(N))
    rng.shuffle(vals)
    enc = [vals[0]]
    for i in range(N):
        if i < N - 1:
            enc += [1, vals[i + 1]]
        else:
            enc.append(0)
    return {'encoding': enc}


def random_tree(rng):
    # Random shape with small values, so repeats along the paths are common.
    vals = [rng.int(0, 50) for _ in range(N)]
    enc = [vals[0]]
    nxt = 1
    i = 0
    while i < nxt:
        k = 0 if nxt >= N else min(rng.int(1, 3), N - nxt)
        enc.append(k)
        for _ in range(k):
            enc.append(vals[nxt])
            nxt += 1
        i += 1
    return {'encoding': enc}


def wide_equal(rng):
    # A root with 99,999 children, all with the same value.
    return {'encoding': [7, N - 1] + [7] * (N - 1) + [0] * (N - 1)}
