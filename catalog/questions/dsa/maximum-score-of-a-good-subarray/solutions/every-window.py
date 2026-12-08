def maximum_score(nums: list[int], k: int) -> int:
    best = 0
    for i in range(k + 1):
        low = min(nums[i:k + 1])
        for j in range(k, len(nums)):
            low = min(low, nums[j])
            best = max(best, low * (j - i + 1))
    return best
