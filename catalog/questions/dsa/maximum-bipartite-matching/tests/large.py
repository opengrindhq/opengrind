"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_pairs(rng):
    pool = [[a, b] for a in range(1, 101) for b in range(1, 101)]
    return {"n": 100, "m": 100, "edges": rng.sample(pool, 100)}


def dense_pairs(rng):
    pool = [[a, b] for a in range(1, 101) for b in range(1, 11)]
    return {"n": 100, "m": 100, "edges": rng.sample(pool, 100)}


def tall_pairs(rng):
    pool = [[a, b] for a in range(1, 101) for b in range(1, 4)]
    return {"n": 100, "m": 3, "edges": rng.sample(pool, 100)}


def one_girl(rng):
    return {"n": 100, "m": 100, "edges": [[a, 1] for a in range(1, 101)]}


def chain(rng):
    edges = []
    for i in range(1, 51):
        edges.append([i, i])
    for i in range(1, 50):
        edges.append([i, i + 1])
    rng.shuffle(edges)
    return {"n": 50, "m": 50, "edges": edges}
