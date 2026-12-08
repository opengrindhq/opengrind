"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000
TOP = 100_000_000


def random_pairs(rng):
    return {"nums": [rng.int(1, TOP) for _ in range(N)], "target": [rng.int(1, TOP) for _ in range(N)]}


def ones_to_max(rng):
    return {"nums": [1] * N, "target": [TOP] * N}


def alternating(rng):
    return {"nums": [1 if i % 2 == 0 else TOP for i in range(N)],
            "target": [TOP if i % 2 == 0 else 1 for i in range(N)]}
