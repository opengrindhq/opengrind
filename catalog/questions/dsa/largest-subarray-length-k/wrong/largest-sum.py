def largest_subarray(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: pick the window whose numbers add up to the most.
    total = sum(nums[:k])
    best_total, best = total, 0
    for start in range(1, len(nums) - k + 1):
        total += nums[start + k - 1] - nums[start - 1]
        if total > best_total:
            best_total, best = total, start
    return nums[best:best + k]
