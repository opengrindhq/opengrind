"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Node labels are shuffled (the root stays 0), so a parent's number can be larger than its child's.
    names = list(range(1, N))
    rng.shuffle(names)
    label = [0] + names  # label[i] is the number given to the i-th node built
    parent = [-1] * N
    for i in range(1, N):
        parent[label[i]] = label[rng.int(0, i - 1)]
    letters = [""] * N
    for i in range(N):
        letters[label[i]] = chr(97 + rng.int(0, 2))
    return {"parent": parent, "s": "".join(letters)}


def deep_path(rng):
    # One long line from the root down: every node has a single child, so the recursion goes N levels deep.
    parent = [-1] + list(range(N - 1))
    return {"parent": parent, "s": "".join(chr(97 + rng.int(0, 1)) for _ in range(N))}


def wide_star(rng):
    # Every node hangs off the root, with four letters, so the best path bends at the root.
    parent = [-1] + [0] * (N - 1)
    return {"parent": parent, "s": "".join(chr(97 + rng.int(0, 3)) for _ in range(N))}
