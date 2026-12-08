# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000


def random_graph(rng):
    sizes = [rng.int(1, 1_000_000_000) for _ in range(N)]
    edges = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)]
    return {'sizes': sizes, 'edges': edges, 'k': 1000}


def long_chain(rng):
    # Every city is linked to the next, so one group holds them all and K is the full count.
    sizes = [rng.int(1, 1_000_000_000) for _ in range(N)]
    edges = [[i, i + 1] for i in range(N - 1)]
    return {'sizes': sizes, 'edges': edges, 'k': N}


def equal_tree(rng):
    # Every city has the largest size, and the links form a tree, so the whole network is one group.
    sizes = [1_000_000_000] * N
    edges = [[i, i // 2] for i in range(1, N)]
    return {'sizes': sizes, 'edges': edges, 'k': N // 2}
