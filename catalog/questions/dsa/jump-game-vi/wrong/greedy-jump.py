def max_result(nums: list[int], k: int) -> int:
    # Wrong on purpose: from each index, always jump to the largest number in reach.
    n = len(nums)
    total = nums[0]
    i = 0
    while i < n - 1:
        far = min(n - 1, i + k)
        i = max(range(i + 1, far + 1), key=lambda j: (nums[j], -j))
        total += nums[i]
    return total
