"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_tree(rng):
    # A full tree of N nodes, shaped like a heap, with random values.
    return {"root": [rng.int(-10_000, 10_000) for _ in range(N)]}


def left_chain(rng):
    # Every node has only a left child: one chain N nodes deep.
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    out = [vals[0]]
    for k in range(1, N):
        out.append(vals[k])
        if k < N - 1:
            out.append(None)
    return {"root": out}


def extreme_values(rng):
    # Heap-shaped tree of N nodes, every value at one of the two limits.
    return {"root": [10_000 if rng.int(0, 1) == 1 else -10_000 for _ in range(N)]}
