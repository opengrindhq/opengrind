from bisect import bisect_left


def count_smaller_or_equal(a: list[int], b: list[int]) -> list[int]:
    # Wrong on purpose: counts only the values below x, leaving out the equal ones.
    sorted_b = sorted(b)
    return [bisect_left(sorted_b, x) for x in a]
