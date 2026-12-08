"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_list(rng):
    # Values drawn at random across the whole range, so the best pair can be anywhere.
    return {"head": [rng.int(1, 100_000) for _ in range(N)]}


def middle_spike(rng):
    # Every value is 1 except the two middle nodes, which are both at the limit. They are twins of each other.
    head = [1] * N
    head[N // 2 - 1] = 100_000
    head[N // 2] = 100_000
    return {"head": head}


def alternating_list(rng):
    # Values alternate between 1 and 100,000, so every twin pair sums to 100,001.
    return {"head": [1 if i % 2 == 0 else 100_000 for i in range(N)]}
