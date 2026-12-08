def min_pair_sum(nums: list[int]) -> int:
    ordered = sorted(nums)
    n = len(ordered)
    return max(ordered[i] + ordered[n - 1 - i] for i in range(n // 2))
