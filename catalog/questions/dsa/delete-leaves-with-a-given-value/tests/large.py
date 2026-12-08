"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 3000


def long_chain(rng):
    # The top node holds 1 and every node under it holds the target, so the chain falls away one node at a time.
    # Each node's left child is the next node down, and its right child is empty.
    vals = [1] + [2] * (N - 1)
    out = [vals[0]]
    for v in vals[1:]:
        out += [v, None]
    while out and out[-1] is None:
        out.pop()
    return {"root": out, "target": 2}


def random_complete(rng):
    # A complete tree of 3000 nodes with values from 1 to 5. Level order is just the list, with no gaps.
    return {"root": [rng.int(1, 5) for _ in range(N)], "target": 3}


def all_target(rng):
    # Every node holds the top of the value range, so the whole tree is removed.
    return {"root": [1000] * N, "target": 1000}
