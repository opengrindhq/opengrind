"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_small(rng):
    return {"positions": [rng.int(0, 30) for _ in range(20)], "ranges": [rng.int(0, 10) for _ in range(20)]}


def random_full(rng):
    return {"positions": [rng.int(0, 1_000_000) for _ in range(N)], "ranges": [rng.int(0, 1_000_000) for _ in range(N)]}


def same_spot_full(rng):
    # Every lamp stands on one spot; only the reach differs.
    return {"positions": [500_000] * N, "ranges": [rng.int(0, 1_000_000) for _ in range(N)]}


def spread_full(rng):
    # Distinct spots, no reach: the answer is the smallest spot used.
    spots = rng.sample(list(range(0, 1_000_001)), N)
    return {"positions": spots, "ranges": [0] * N}
