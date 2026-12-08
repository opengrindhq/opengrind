"""Generators for the large tests. Each takes the seeded rng and returns the arguments by name."""

N = 100_000


def random_tree(rng):
    coins = [rng.int(0, 1) for _ in range(N)]
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {"coins": coins, "edges": edges}


def deep_path(rng):
    # One long path with coins only at the two ends: the walk must cross the whole path.
    coins = [0] * N
    coins[0] = 1
    coins[N - 1] = 1
    edges = [[i, i + 1] for i in range(N - 1)]
    return {"coins": coins, "edges": edges}


def star_leaves(rng):
    # A star whose centre holds no coin and whose 99,999 leaves all do.
    coins = [1] * N
    coins[0] = 0
    edges = [[0, i] for i in range(1, N)]
    return {"coins": coins, "edges": edges}
