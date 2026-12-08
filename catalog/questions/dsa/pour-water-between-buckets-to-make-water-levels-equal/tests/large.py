"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_buckets(rng):
    return {"buckets": [rng.int(0, 10_000) for _ in range(N)], "loss": rng.int(0, 99)}


def full_buckets(rng):
    # Every bucket full: the level is the limit itself, with no water lost.
    return {"buckets": [10_000] * N, "loss": 0}


def alternating_buckets(rng):
    # Full and empty buckets in turn, with the most loss allowed.
    return {"buckets": [10_000 if i % 2 == 0 else 0 for i in range(N)], "loss": 99}
