"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_tree(rng):
    # Each node hangs off a random earlier node. Costs are non-zero, with random signs.
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    cost = [(-1 if rng.int(0, 1) else 1) * rng.int(1, 10_000) for _ in range(N)]
    return {"edges": edges, "cost": cost}


def path_tree(rng):
    # A single chain of nodes: the deepest tree possible at this size.
    edges = [[i, i + 1] for i in range(N - 1)]
    cost = [(-1 if rng.int(0, 1) else 1) * rng.int(1, 10_000) for _ in range(N)]
    return {"edges": edges, "cost": cost}


def star_tree(rng):
    # Node 0 is joined to every other node, so the root's subtree holds everything.
    edges = [[0, i] for i in range(1, N)]
    cost = [(-1 if rng.int(0, 1) else 1) * rng.int(1, 10_000) for _ in range(N)]
    return {"edges": edges, "cost": cost}
