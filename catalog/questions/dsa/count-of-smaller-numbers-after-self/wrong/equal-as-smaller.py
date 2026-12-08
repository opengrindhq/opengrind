from bisect import bisect_right, insort


def count_smaller(nums: list[int]) -> list[int]:
    # Wrong on purpose: counts values equal to the current one as smaller too.
    ordered: list[int] = []
    counts = [0] * len(nums)
    for i in range(len(nums) - 1, -1, -1):
        counts[i] = bisect_right(ordered, nums[i])
        insort(ordered, nums[i])
    return counts
