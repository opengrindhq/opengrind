def max_result(nums: list[int], k: int) -> int:
    # Wrong on purpose: each index only looks back k - 1 places, so a jump of exactly k is never counted.
    best = [0] * len(nums)
    best[0] = nums[0]
    for i in range(1, len(nums)):
        lo = max(0, i - k + 1)
        best[i] = nums[i] + max(best[lo:i], default=0)
    return best[-1]
