def max_result(nums: list[int], k: int) -> int:
    best = [0] * len(nums)
    best[0] = nums[0]
    for i in range(1, len(nums)):
        best[i] = nums[i] + max(best[max(0, i - k):i])
    return best[-1]
