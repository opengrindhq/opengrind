"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_tree(rng):
    parent = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    rebellious = [0] + [rng.int(0, 1) for _ in range(1, N)]
    return {"parent": parent, "rebellious": rebellious}


def chain_rebels(rng):
    # A single line of rebellious nodes: removals go in number order, and the simulation rescans the already removed prefix every round.
    return {"parent": [-1] + list(range(N - 1)), "rebellious": [0] + [1] * (N - 1)}


def no_answer(rng):
    parent = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    return {"parent": parent, "rebellious": [0] * N}
