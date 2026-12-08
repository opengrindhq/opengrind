def max_sum(nums: list[int]) -> int:
    # Wrong on purpose: only neighbouring numbers in the array are compared, not every pair.
    best = -1
    for i in range(len(nums) - 1):
        a, b = nums[i], nums[i + 1]
        if max(str(a)) == max(str(b)):
            best = max(best, a + b)
    return best
