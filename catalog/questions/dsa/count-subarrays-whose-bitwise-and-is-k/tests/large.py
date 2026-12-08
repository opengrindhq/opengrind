"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # Values spread over the whole range, with k = 0: most subarrays drop to 0 quickly.
    return {"nums": [rng.int(0, 1_000_000_000) for _ in range(N)], "k": 0}


def all_max(rng):
    # Every value is the largest allowed and k matches them, so every subarray counts.
    return {"nums": [1_000_000_000] * N, "k": 1_000_000_000}


def small_bits(rng):
    # Small values with a random target: the AND keeps losing few bits, so the lists stay short.
    return {"nums": [rng.int(0, 1023) for _ in range(N)], "k": rng.int(0, 1023)}
