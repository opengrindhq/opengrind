def maximum_score(nums: list[int], k: int) -> int:
    best = 0
    for left in range(k + 1):
        low = nums[left]
        for i in range(left, k):
            low = min(low, nums[i])
        for right in range(k, len(nums)):
            low = min(low, nums[right])
            width = right - left + 1
            score = low * width
            best = max(best, score)
    return best
