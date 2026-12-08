# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_tree(rng):
    # Each process after the first picks a random earlier process as its parent.
    parent = [0] * (N + 1)
    for label in range(2, N + 1):
        parent[label] = rng.int(1, label - 1)
    order = list(range(1, N + 1))
    rng.shuffle(order)
    return {"pid": order, "ppid": [parent[p] for p in order], "kill": rng.int(1, N)}


def deep_chain(rng):
    # One chain of every process: killing process 1 takes all of them, so the walk goes N deep.
    order = list(range(1, N + 1))
    rng.shuffle(order)
    return {"pid": order, "ppid": [p - 1 for p in order], "kill": 1}
