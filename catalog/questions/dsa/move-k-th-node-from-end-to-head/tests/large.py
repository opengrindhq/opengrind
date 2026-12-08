"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 200_000


def random_list(rng):
    return {"head": [rng.int(-10**9, 10**9) for _ in range(N)], "k": rng.int(1, N)}


def ascending_list(rng):
    # Values rise by one each step, so every position holds a distinct value.
    return {"head": list(range(1, N + 1)), "k": rng.int(1, N - 1)}


def full_head(rng):
    # k equals the length, so the head itself is the node that moves.
    return {"head": [rng.int(-10**9, 10**9) for _ in range(N)], "k": N}
