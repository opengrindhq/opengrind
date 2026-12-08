"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def random_pair(rng):
    # A shift, then 198 surviving values that stay within 0 to 1000 after it, plus two deleted values at random.
    x = rng.int(-200, 200)
    low, high = max(0, -x), min(1000, 1000 - x)
    kept = [rng.int(low, high) for _ in range(N - 2)]
    nums1 = kept + [rng.int(0, 1000), rng.int(0, 1000)]
    rng.shuffle(nums1)
    nums2 = [v + x for v in kept]
    rng.shuffle(nums2)
    return {"nums1": nums1, "nums2": nums2}


def few_values(rng):
    # Only a handful of distinct values, so many deletions give the same candidate.
    x = rng.int(-3, 3)
    kept = [rng.int(10, 14) for _ in range(N - 2)]
    nums1 = kept + [rng.int(10, 14), rng.int(10, 14)]
    rng.shuffle(nums1)
    nums2 = [v + x for v in kept]
    rng.shuffle(nums2)
    return {"nums1": nums1, "nums2": nums2}


def end_values(rng):
    # Only the two ends of the range appear, with no shift.
    kept = [rng.int(0, 1) * 1000 for _ in range(N - 2)]
    nums1 = kept + [rng.int(0, 1) * 1000, rng.int(0, 1) * 1000]
    rng.shuffle(nums1)
    nums2 = list(kept)
    rng.shuffle(nums2)
    return {"nums1": nums1, "nums2": nums2}
