"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def large_hit(rng):
    vals = [rng.int(-1000000000, 1000000000) for _ in range(N)]
    return {"head": vals, "k": vals[rng.int(0, N - 1)]}


def large_last(rng):
    # The wanted value sits in the very last node.
    vals = [rng.int(-1000000000, 1000000000) for _ in range(N)]
    return {"head": vals, "k": vals[-1]}


def large_miss(rng):
    # Every node holds an even value, so the odd K is never found.
    vals = [2 * rng.int(-500000000, 500000000) for _ in range(N)]
    return {"head": vals, "k": 1}
