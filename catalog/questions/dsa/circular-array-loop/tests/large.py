"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def random_row(rng):
    return {"nums": [rng.int(1, 1000) * (1 if rng.int(0, 1) else -1) for _ in range(N)]}


def long_chain(rng):
    # Every index jumps forward one place except the last, which jumps back. The walks run long and never loop.
    return {"nums": [1] * (N - 1) + [-1]}


def all_backward(rng):
    # One loop through every index, all jumping backward.
    return {"nums": [-1] * N}
