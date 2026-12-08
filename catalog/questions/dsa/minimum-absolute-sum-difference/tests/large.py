"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_pairs(rng):
    return {
        "nums1": [rng.int(1, 100_000) for _ in range(N)],
        "nums2": [rng.int(1, 100_000) for _ in range(N)],
    }


def wrap_total(rng):
    # Every gap is 99,999 and no copy helps, so the total is about 10 billion and must be taken modulo.
    return {"nums1": [1] * N, "nums2": [100_000] * N}


def rising_against_falling(rng):
    # nums1 rises from 1 while nums2 falls from 100,000, so the closest copies sit far from most targets.
    return {"nums1": [i + 1 for i in range(N)], "nums2": [N - i for i in range(N)]}


def total_just_over_modulus(rng):
    # 10,001 gaps of 99,999 make a total just over 1,000,000,007, so its remainder (89,992) is smaller than
    # the best saving (99,999). The saving must come off before the modulo is taken.
    m = 10_001
    return {"nums1": [1] * m + [100_000], "nums2": [100_000] * (m + 1)}
