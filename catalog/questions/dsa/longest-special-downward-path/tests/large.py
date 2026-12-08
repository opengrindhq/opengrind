"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def deep_chain_repeats(rng):
    # A path of N nodes, values 0 to 3: every root path repeats values quickly.
    edges = [[i - 1, i, rng.int(1, 1_000)] for i in range(1, N)]
    nums = [rng.int(0, 3) for _ in range(N)]
    return {"edges": edges, "nums": nums}


def random_tree_large(rng):
    # Each node hangs under a random earlier node, so the depth stays small.
    edges = [[rng.int(0, i - 1), i, rng.int(1, 1_000)] for i in range(1, N)]
    nums = [rng.int(0, 50_000) for _ in range(N)]
    return {"edges": edges, "nums": nums}


def chain_distinct_large(rng):
    # A path where every value is different.
    edges = [[i - 1, i, rng.int(1, 1_000)] for i in range(1, N)]
    nums = rng.sample(range(0, 50_001), N)
    return {"edges": edges, "nums": nums}


def caterpillar_large(rng):
    # A spine of half the nodes, with every other node hanging off a random spine node.
    half = N // 2
    edges = [[i - 1, i, rng.int(1, 1_000)] if i < half else [rng.int(0, half - 1), i, rng.int(1, 1_000)]
             for i in range(1, N)]
    nums = [rng.int(0, 40) for _ in range(N)]
    return {"edges": edges, "nums": nums}
