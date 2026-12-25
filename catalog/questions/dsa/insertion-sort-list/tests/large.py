"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 5000


def random_max(rng):
    return {"head": [rng.int(-5000, 5000) for _ in range(N)]}


def descending_max(rng):
    # Every node has to move to the front, so each walk stops at its first comparison.
    return {"head": [5000 - i for i in range(N)]}


def alternating_limits(rng):
    # The two ends of the value range, interleaved: each low value moves to the front, each high one to the back.
    return {"head": [5000 if i % 2 else -5000 for i in range(N)]}
