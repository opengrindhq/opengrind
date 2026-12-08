"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Each node hangs off a random earlier node, so the tree is shallow and bushy.
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {"edges": edges, "bob": rng.int(1, N - 1), "amount": [2 * rng.int(-5_000, 5_000) for _ in range(N)]}


def caterpillar(rng):
    # A spine of half the nodes, with a leaf hanging off every spine node: about N / 2 leaves, each deep.
    spine = N // 2
    edges = [[i, i + 1] for i in range(spine - 1)] + [[i, spine + i] for i in range(spine)]
    return {"edges": edges, "bob": spine - 1, "amount": [2 * rng.int(-5_000, 5_000) for _ in range(N)]}


def star_large(rng):
    edges = [[0, i] for i in range(1, N)]
    return {"edges": edges, "bob": rng.int(1, N - 1), "amount": [2 * rng.int(-5_000, 5_000) for _ in range(N)]}


def chain_all_max(rng):
    # Every gate pays the most, along a long path that Alice walks almost in full.
    edges = [[i, i + 1] for i in range(N - 1)]
    return {"edges": edges, "bob": 1, "amount": [10_000] * N}
