def longest_subarray_sum_at_most_k(nums: list[int], k: int) -> int:
    best = 0
    n = len(nums)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += nums[end]
            if total <= k:
                best = max(best, end - start + 1)
    return best
