# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_forest(rng):
    n = 100_000
    parents = []
    for i in range(n):
        if i == 0 or rng.int(0, 9) == 0:
            parents.append(-1)
        else:
            parents.append(rng.int(0, i - 1))
    return {"parents": parents, "target": rng.int(0, n - 1)}


def long_chain(rng):
    # One chain from root 0 down to node 99,999: each node's parent is the node before it.
    n = 100_000
    parents = [-1] + [i - 1 for i in range(1, n)]
    return {"parents": parents, "target": rng.int(1, n - 1)}


def two_chains(rng):
    # Two separate chains, each of 50,000 nodes, with roots 0 and 50,000.
    n = 100_000
    half = n // 2
    parents = []
    for i in range(n):
        if i == 0 or i == half:
            parents.append(-1)
        else:
            parents.append(i - 1)
    return {"parents": parents, "target": rng.int(1, half - 1)}
