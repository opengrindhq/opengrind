"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2500


def random_list(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)]}


def rising_list(rng):
    # Strictly rising across the whole range, so the answer is the full length.
    return {"nums": [-10_000 + i * 8 for i in range(N)]}


def alternating_list(rng):
    # Two extremes take turns, so no rising run can hold more than two values.
    return {"nums": [-10_000 if i % 2 == 0 else 10_000 for i in range(N)]}


def small_range_list(rng):
    # Only four distinct values, so many repeats and a short answer.
    return {"nums": [rng.int(0, 3) for _ in range(N)]}
