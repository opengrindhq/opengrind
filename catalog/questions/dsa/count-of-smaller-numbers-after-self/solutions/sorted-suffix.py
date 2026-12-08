from bisect import bisect_left, insort


def count_smaller(nums: list[int]) -> list[int]:
    ordered: list[int] = []  # values to the right of the current position, kept sorted
    counts = [0] * len(nums)
    for i in range(len(nums) - 1, -1, -1):
        counts[i] = bisect_left(ordered, nums[i])
        insort(ordered, nums[i])
    return counts
