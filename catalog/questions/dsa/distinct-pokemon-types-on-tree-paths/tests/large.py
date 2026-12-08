# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 10_000
Q = 100_000


def random_tree(rng):
    # Each city joins a random earlier city, so the tree is shallow and bushy.
    labels = list(range(N))
    rng.shuffle(labels)
    roads = [[labels[i], labels[rng.int(0, i - 1)]] for i in range(1, N)]
    types = [rng.int(1, 1_000_000_000) for _ in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(Q)]
    return {"n": N, "roads": roads, "types": types, "queries": queries}


def chain_tree(rng):
    # One long path with few types, so routes are long and types repeat often.
    labels = list(range(N))
    rng.shuffle(labels)
    roads = [[labels[i - 1], labels[i]] for i in range(1, N)]
    types = [rng.int(1, 40) for _ in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(Q)]
    return {"n": N, "roads": roads, "types": types, "queries": queries}


def distinct_types(rng):
    # Every city has its own type, spread up to the limit, on a fairly deep tree.
    labels = list(range(N))
    rng.shuffle(labels)
    roads = [[labels[i], labels[rng.int(max(0, i - 50), i - 1)]] for i in range(1, N)]
    types = [1 + i * 99_991 for i in range(N)]
    rng.shuffle(types)
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(Q)]
    return {"n": N, "roads": roads, "types": types, "queries": queries}
