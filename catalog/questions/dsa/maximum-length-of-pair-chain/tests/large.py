"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_pairs(rng):
    pairs = []
    for _ in range(N):
        a = rng.int(-1000, 999)
        b = rng.int(a + 1, 1000)
        pairs.append([a, b])
    return {"pairs": pairs}


def tiny_steps(rng):
    # Disjoint pairs covering the whole range, from -1000 to 1000, in a shuffled order.
    pairs = [[-1000 + 2 * i, -999 + 2 * i] for i in range(N - 1)] + [[998, 1000]]
    rng.shuffle(pairs)
    return {"pairs": pairs}


def all_cross_zero(rng):
    # Every pair straddles zero, so no two of them can share a chain.
    pairs = []
    for _ in range(N):
        pairs.append([-rng.int(1, 1000), rng.int(1, 1000)])
    return {"pairs": pairs}
