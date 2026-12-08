"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def large_random(rng):
    return {
        "values": [rng.int(0, 20_000) for _ in range(N)],
        "labels": [rng.int(0, 20_000) for _ in range(N)],
        "num_wanted": rng.int(1, N),
        "use_limit": rng.int(1, 50),
    }


def large_few_labels(rng):
    # Only ten labels, so the per-label limit binds for most of the items.
    return {
        "values": [rng.int(0, 20_000) for _ in range(N)],
        "labels": [rng.int(0, 9) for _ in range(N)],
        "num_wanted": rng.int(1_000, 15_000),
        "use_limit": rng.int(1, 3),
    }


def large_paired_labels(rng):
    # Values fall from the limit down to 1, and every label sits on two neighbouring items.
    return {
        "values": [20_000 - i for i in range(N)],
        "labels": [i // 2 for i in range(N)],
        "num_wanted": N,
        "use_limit": 1,
    }
