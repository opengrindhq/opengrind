"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def big_random(rng):
    # Random values across the whole range, with k near its largest value.
    nums = [rng.int(1, 1_000_000_000) for _ in range(N)]
    return {"nums": nums, "k": rng.int(50_000_000, 100_000_000)}


def big_spread(rng):
    # Distinct values spread over a wide range, so the free numbers sit in many small gaps.
    nums = rng.sample(range(1, 1_000_000_001), N)
    return {"nums": nums, "k": rng.int(90_000_000, 100_000_000)}


def big_repeats(rng):
    # Many repeats of a few small values: the gaps are short and the list has many duplicates.
    nums = [rng.int(1, 1_000) for _ in range(N)]
    return {"nums": nums, "k": 100_000_000}
