def count_subarrays(nums: list[int], k: int) -> int:
    n = len(nums)
    pos = nums.index(k)
    # Each value above k counts +1, each below k counts -1, and k itself counts 0.
    # k is the median of a subarray exactly when the signs in it add up to 0 or 1.
    prefix = [0] * (n + 1)
    for i, x in enumerate(nums):
        prefix[i + 1] = prefix[i] + (x > k) - (x < k)
    # The subarray from index left up to end - 1 has sum prefix[end] - prefix[left].
    left_counts = {}
    for left in range(pos + 1):
        left_counts[prefix[left]] = left_counts.get(prefix[left], 0) + 1
    total = 0
    for end in range(pos + 1, n + 1):
        total += left_counts.get(prefix[end], 0) + left_counts.get(prefix[end] - 1, 0)
    return total
