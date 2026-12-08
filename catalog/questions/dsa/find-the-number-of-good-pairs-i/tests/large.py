"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_pairs(rng):
    return {
        "nums1": [rng.int(1, 50) for _ in range(50)],
        "nums2": [rng.int(1, 50) for _ in range(50)],
        "k": rng.int(1, 50),
    }


def all_fifty(rng):
    # Every number of nums1 is at the limit and every divisor is 1, so all 2,500 pairs are good.
    return {"nums1": [50] * 50, "nums2": [1] * 50, "k": 1}


def forty_eight(rng):
    # Every number of nums1 is 48. Most divisors in nums2 times k are too big to divide it.
    return {"nums1": [48] * 50, "nums2": [rng.int(1, 50) for _ in range(50)], "k": rng.int(1, 50)}
