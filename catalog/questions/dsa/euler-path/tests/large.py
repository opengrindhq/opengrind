# Generators for the large tests, at the limit of 100 nodes. Each takes the seeded rng and returns the arguments.
N = 100


def chain_100(rng):
    return {"n": N, "edges": [[i, i + 1] for i in range(N - 1)]}


def cycle_100(rng):
    return {"n": N, "edges": [[i, (i + 1) % N] for i in range(N)]}


def random_100(rng):
    pairs = [[i, j] for i in range(N) for j in range(i + 1, N)]
    edges = []
    for p in rng.sample(pairs, 100):
        if rng.int(0, 1) == 1:
            edges.append([p[1], p[0]])
        else:
            edges.append([p[0], p[1]])
    return {"n": N, "edges": edges}
