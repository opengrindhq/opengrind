def subarray_sum(nums: list[int]) -> int:
    prefix = [0]  # prefix[j] is the total of the first j values
    for x in nums:
        prefix.append(prefix[-1] + x)
    total = 0
    for i, x in enumerate(nums):
        start = max(0, i - x)
        total += prefix[i + 1] - prefix[start]
    return total
