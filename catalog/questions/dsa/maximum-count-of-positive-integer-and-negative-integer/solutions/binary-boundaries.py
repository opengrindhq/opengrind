from bisect import bisect_left, bisect_right


def maximum_count(nums: list[int]) -> int:
    negatives = bisect_left(nums, 0)
    positives = len(nums) - bisect_right(nums, 0)
    return max(negatives, positives)
