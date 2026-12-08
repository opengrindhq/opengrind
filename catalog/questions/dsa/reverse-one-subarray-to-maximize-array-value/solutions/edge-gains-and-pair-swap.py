def max_value_after_reverse(nums: list[int]) -> int:
    n = len(nums)
    base = 0
    for i in range(n - 1):
        base += abs(nums[i] - nums[i + 1])
    gain = 0
    for i in range(n - 1):
        # Reversing the prefix up to i joins nums[0] to nums[i + 1]; reversing the suffix from i + 1 joins nums[n - 1] to nums[i].
        gain = max(gain, abs(nums[0] - nums[i + 1]) - abs(nums[i] - nums[i + 1]))
        gain = max(gain, abs(nums[n - 1] - nums[i]) - abs(nums[i] - nums[i + 1]))
    low = min(max(nums[i], nums[i + 1]) for i in range(n - 1))
    high = max(min(nums[i], nums[i + 1]) for i in range(n - 1))
    gain = max(gain, 2 * (high - low))
    return base + gain
