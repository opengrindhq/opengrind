# Generators for the large tests. Each takes the harness rng and returns the arguments by name.


def random_tree(rng):
    n = 100000
    parents = [-1] + [rng.int(0, i - 1) for i in range(1, n)]
    return {"parents": parents, "target": rng.int(0, n - 1)}


def deep_chain(rng):
    n = 100000
    parents = [-1] + list(range(0, n - 1))
    return {"parents": parents, "target": rng.int(n // 2, n - 1)}


def wide_star(rng):
    n = 100000
    parents = [-1] + [0] * (n - 1)
    return {"parents": parents, "target": rng.int(1, n - 1)}
