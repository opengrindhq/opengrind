def longest_subarray_sum_at_most_k(nums: list[int], k: int) -> int:
    best = 0
    n = len(nums)
    for start in range(n):
        total = 0
        longest = 0  # the longest run from this start with a sum of at most k
        for end in range(start, n):
            total += nums[end]
            if total <= k:
                longest = end - start + 1
        best = max(best, longest)
    return best
