def longest_arithmetic_subarray(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for start in range(n - 1):
        step = nums[start + 1] - nums[start]
        end = start + 2
        while end < n and nums[end] - nums[end - 1] == step:
            end += 1
        length = end - start  # the value at end is the first one left out
        best = max(best, length)
    return best
