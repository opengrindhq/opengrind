"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def full_both(rng):
    # Both lists hold all nine digits in random order, so every digit is shared and the answer is the smallest digit, 1.
    return {"nums1": rng.sample(range(1, 10), 9), "nums2": rng.sample(range(1, 10), 9)}


def split_digits(rng):
    # Nine distinct digits split into two disjoint lists, so the answer is a two-digit number.
    digits = rng.sample(range(1, 10), 9)
    return {"nums1": digits[:5], "nums2": digits[5:]}


def random_sizes(rng):
    # Random list lengths from 1 to 9, drawn from the full digit range.
    return {"nums1": rng.sample(range(1, 10), rng.int(1, 9)), "nums2": rng.sample(range(1, 10), rng.int(1, 9))}
