from bisect import bisect_right


def count_smaller_or_equal(a: list[int], b: list[int]) -> list[int]:
    sorted_b = sorted(b)
    return [bisect_right(sorted_b, x) for x in a]
