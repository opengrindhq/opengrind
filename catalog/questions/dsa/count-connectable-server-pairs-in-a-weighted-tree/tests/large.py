"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
MAX_LENGTH = 10 ** 6


def random_tree(rng):
    # Each new server joins a random earlier one; server names are shuffled so the shape is not visible.
    names = list(range(N))
    rng.shuffle(names)
    edges = [[names[i], names[rng.int(0, i - 1)], rng.int(1, MAX_LENGTH)] for i in range(1, N)]
    return {"edges": edges, "signal_speed": rng.int(1, 20)}


def deep_path(rng):
    # One line of servers, so every walk from a server runs the whole length of the tree.
    edges = [[i, i + 1, rng.int(1, MAX_LENGTH)] for i in range(N - 1)]
    return {"edges": edges, "signal_speed": rng.int(1, 3)}


def balanced_tree(rng):
    # A full binary tree: server i hangs below server (i - 1) // 2.
    edges = [[i, (i - 1) // 2, rng.int(1, MAX_LENGTH)] for i in range(1, N)]
    return {"edges": edges, "signal_speed": rng.int(1, 6)}
