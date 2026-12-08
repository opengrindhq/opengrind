"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

# An answer is stored in full, so these lists stay short enough for the answer store; the values keep the
# full range.
N = 1500


def random_distinct(rng):
    return {"nums": rng.sample(list(range(0, 100_001)), N)}


def shuffled_line(rng):
    # Evenly spaced values from 100,000 down: sorted order is one straight line, so the sorted answer fails.
    nums = [100_000 - 60 * i for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums}
