def count_subarrays(nums: list[int], k: int) -> int:
    # Slip: for an even-length subarray, the median is taken as the right of the two middle values.
    n = len(nums)
    pos = nums.index(k)
    prefix = [0] * (n + 1)
    for i, x in enumerate(nums):
        prefix[i + 1] = prefix[i] + (x > k) - (x < k)
    left_counts = {}
    for left in range(pos + 1):
        left_counts[prefix[left]] = left_counts.get(prefix[left], 0) + 1
    total = 0
    for end in range(pos + 1, n + 1):
        total += left_counts.get(prefix[end], 0) + left_counts.get(prefix[end] + 1, 0)
    return total
