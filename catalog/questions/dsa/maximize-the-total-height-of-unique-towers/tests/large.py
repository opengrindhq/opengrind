"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_caps(rng):
    # Caps spread across the whole range, so the answer is a real choice and not -1.
    return {"maximum_height": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def all_max(rng):
    # Every cap at the limit: the total is about 10^14, far past 32 bits.
    return {"maximum_height": [1_000_000_000] * N}


def all_ones(rng):
    # Every cap is 1, so only one tower can stand: no valid set of heights exists.
    return {"maximum_height": [1] * N}
