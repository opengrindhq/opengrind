"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def disjoint_halves(rng):
    # 1,000 negative values against 1,000 positive values: nothing is shared, so both answers are full.
    negatives = list(range(-1000, 0))
    positives = list(range(1, 1001))
    rng.shuffle(negatives)
    rng.shuffle(positives)
    return {"nums1": negatives, "nums2": positives}


def random_lists(rng):
    return {
        "nums1": [rng.int(-1000, 1000) for _ in range(1000)],
        "nums2": [rng.int(-1000, 1000) for _ in range(1000)],
    }
