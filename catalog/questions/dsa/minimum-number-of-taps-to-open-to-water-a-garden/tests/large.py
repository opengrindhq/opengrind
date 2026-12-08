"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def all_zero(rng):
    # No tap waters anything, so the garden can never be covered.
    return {"n": N, "ranges": [0] * (N + 1)}


def all_ones(rng):
    # Every tap waters only its neighbours. Thousands of taps are needed, one after another.
    return {"n": N, "ranges": [1] * (N + 1)}


def capped(rng):
    # Every range at the limit: each tap waters 201 spots, so the cover is spread out.
    return {"n": N, "ranges": [100] * (N + 1)}


def random_ranges(rng):
    return {"n": N, "ranges": [rng.int(0, 100) for _ in range(N + 1)]}
