"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30_000


def random_tree_big(rng):
    # Each node after the first hangs off a random earlier node. Values are small, so many pairs match.
    vals = [rng.int(0, 50) for _ in range(N)]
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {"vals": vals, "edges": edges}


def equal_star_big(rng):
    # Every node holds the same value and hangs off node 0: every pair of nodes makes a good path.
    return {"vals": [5] * N, "edges": [[0, i] for i in range(1, N)]}


def rising_line_big(rng):
    # A straight line whose values rise, so each search from a node runs back over everything before it.
    return {"vals": [3 * i for i in range(N)], "edges": [[i, i + 1] for i in range(N - 1)]}
