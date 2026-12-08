"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def max_random(rng):
    piles = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"piles": piles, "h": rng.int(N, 2_000_000)}


def max_tight(rng):
    # The hours equal the number of heaps, so each heap takes one hour and the answer is the largest heap.
    return {"piles": [rng.int(1, 1_000_000_000) for _ in range(N)], "h": N}


def max_skewed(rng):
    # One huge heap among tiny ones: the answer is the huge heap itself.
    return {"piles": [1_000_000_000] + [1] * (N - 1), "h": N}
