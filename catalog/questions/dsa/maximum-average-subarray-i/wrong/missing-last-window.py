def find_max_average(nums: list[int], k: int) -> float:
    # Wrong on purpose: the loop stops one place early, so the last block is never measured.
    window = sum(nums[:k])
    best = window
    for i in range(k, len(nums) - 1):
        window += nums[i] - nums[i - k]
        best = max(best, window)
    return best / k
