def max_value_after_reverse(nums: list[int]) -> int:
    # Wrong on purpose: only prefixes and suffixes are tried; a piece strictly inside the list is never reversed.
    n = len(nums)
    base = 0
    for i in range(n - 1):
        base += abs(nums[i] - nums[i + 1])
    gain = 0
    for i in range(n - 1):
        gain = max(gain, abs(nums[0] - nums[i + 1]) - abs(nums[i] - nums[i + 1]))
        gain = max(gain, abs(nums[n - 1] - nums[i]) - abs(nums[i] - nums[i + 1]))
    return base + gain
