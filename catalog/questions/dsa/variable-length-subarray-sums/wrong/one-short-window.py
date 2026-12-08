def subarray_sum(nums: list[int]) -> int:
    # Wrong on purpose: each window holds nums[i] values, one short of the nums[i] + 1 it should hold.
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    total = 0
    for i, x in enumerate(nums):
        start = max(0, i - x + 1)
        total += prefix[i + 1] - prefix[start]
    return total
