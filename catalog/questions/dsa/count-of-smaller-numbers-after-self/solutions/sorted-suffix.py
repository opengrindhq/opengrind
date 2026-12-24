from bisect import bisect_left


def count_smaller(nums: list[int]) -> list[int]:
    ordered: list[int] = []  # values to the right of the current position, kept sorted
    counts = [0] * len(nums)
    for i in range(len(nums) - 1, -1, -1):
        place = bisect_left(ordered, nums[i])  # the first place whose value is not smaller
        counts[i] = place
        ordered.insert(place, nums[i])
    return counts
