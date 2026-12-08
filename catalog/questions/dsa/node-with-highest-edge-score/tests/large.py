"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

# Up to 10^5 nodes. Scores can pass 2^31, so the totals need 64-bit room.
N = 100000


def all_into_first(rng):
    # Every node but node 0 points at node 0, and node 0 points at node 1: node 0 collects 4999950000.
    return {"edges": [1] + [0] * (N - 1)}


def all_into_last(rng):
    # Every node but the last points at the last node: it collects 4999950000, the highest label is the answer.
    return {"edges": [N - 1] * (N - 1) + [0]}


def random_top(rng):
    return {"edges": [(i + rng.int(1, N - 1)) % N for i in range(N)]}


def random_medium(rng):
    n = rng.int(3, 200)
    return {"edges": [(i + rng.int(1, n - 1)) % n for i in range(n)]}
