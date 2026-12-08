"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_tree(rng):
    n = 100_000
    arr = []
    for i in range(n):
        if i == 0 or (arr[(i - 1) // 2] is not None and rng.int(1, 20) <= 19):
            arr.append(rng.int(-1, 1))
        else:
            arr.append(None)
    while arr[-1] is None:
        arr.pop()
    return {"root": arr}


def limits_random(rng):
    n = 100_000
    values = [-10_000, 0, 10_000]
    arr = []
    for i in range(n):
        if i == 0 or (arr[(i - 1) // 2] is not None and rng.int(1, 20) <= 19):
            arr.append(values[rng.int(0, 2)])
        else:
            arr.append(None)
    while arr[-1] is None:
        arr.pop()
    return {"root": arr}


def all_zero_full(rng):
    # Every position filled with 0: a complete tree of 100,000 nodes, and every node passes.
    return {"root": [0] * 100_000}
