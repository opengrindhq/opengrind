def longest_subarray(nums: list[int], limit: int) -> int:
    # Wrong on purpose: checks each neighbouring pair, never the largest and smallest of the whole run.
    best = 1
    run = 1
    for i in range(1, len(nums)):
        run = run + 1 if abs(nums[i] - nums[i - 1]) <= limit else 1
        best = max(best, run)
    return best
