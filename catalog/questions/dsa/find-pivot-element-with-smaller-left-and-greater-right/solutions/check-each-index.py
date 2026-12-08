def find_pivot(nums: list[int]) -> int:
    for i, x in enumerate(nums):
        if all(v < x for v in nums[:i]) and all(v > x for v in nums[i + 1:]):
            return x
    return -1
