def find_pivot(nums: list[int]) -> int:
    n = len(nums)
    # Smallest value at or after each index. The extra slot at n stands for an empty right side.
    suffix_min = [0] * (n + 1)
    suffix_min[n] = float('inf')
    for i in range(n - 1, -1, -1):
        suffix_min[i] = min(nums[i], suffix_min[i + 1])
    left_max = -1  # an empty left side passes, since every value is at least 0
    for i, x in enumerate(nums):
        if left_max < x < suffix_min[i + 1]:
            return x
        left_max = max(left_max, x)
    return -1
