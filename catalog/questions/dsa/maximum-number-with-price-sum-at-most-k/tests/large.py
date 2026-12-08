"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def budget_x1(rng):
    # The largest budget with the most counted bits: every set bit counts, so the answer is about 4 * 10^13.
    return {"k": 10**15, "x": 1}


def budget_x8(rng):
    # The largest budget with the fewest counted bits: only bit 8 and bits 16, 24, ... count, so the answer is about 3 * 10^14.
    return {"k": 10**15, "x": 8}


def budget_big(rng):
    # A large budget with a random step, so the answer lands somewhere new each time.
    return {"k": rng.int(10**14, 10**15), "x": rng.int(2, 7)}


def budget_random_small(rng):
    # A modest budget with any step, so most answers are in the thousands.
    return {"k": rng.int(1, 10**6), "x": rng.int(1, 8)}
