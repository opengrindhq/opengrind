def max_average(nums: list[int], k: int) -> float:
    # Wrong on purpose: only runs of exactly k entries are considered.
    best = sum(nums[:k]) / k
    for start in range(1, len(nums) - k + 1):
        best = max(best, sum(nums[start:start + k]) / k)
    return best
