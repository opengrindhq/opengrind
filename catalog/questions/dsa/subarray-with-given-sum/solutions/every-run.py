def subarray_with_given_sum(nums: list[int], target: int) -> list[int]:
    n = len(nums)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += nums[end]  # the sum of the run from start to end
            if total == target:
                return [start, end]
    return [-1, -1]
