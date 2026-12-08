from bisect import bisect_left


def count_smaller_or_equal(a: list[int], b: list[int]) -> list[int]:
    # Wrong on purpose: counts values strictly below each element, leaving out equal ones.
    sorted_b = sorted(b)
    return [bisect_left(sorted_b, x) for x in a]
