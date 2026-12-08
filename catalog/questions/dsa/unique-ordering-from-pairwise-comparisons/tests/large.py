# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def chain_row(rng):
    # Everyone in one chain, in a shuffled order: exactly one order fits.
    order = list(range(N))
    rng.shuffle(order)
    relations = [[order[i], order[i + 1]] for i in range(N - 1)]
    return {"n": N, "relations": relations}


def dropped_link_row(rng):
    # The same chain with one link missing: two chains, so two orders fit.
    order = list(range(N))
    rng.shuffle(order)
    gap = N // 2
    relations = [[order[i], order[i + 1]] for i in range(N - 1) if i != gap]
    return {"n": N, "relations": relations}


def random_pairs(rng):
    # Two hundred thousand random comparisons: almost always contradictory or ambiguous.
    relations = []
    for _ in range(200000):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a == b:
            b = (b + 1) % N
        relations.append([a, b])
    return {"n": N, "relations": relations}
