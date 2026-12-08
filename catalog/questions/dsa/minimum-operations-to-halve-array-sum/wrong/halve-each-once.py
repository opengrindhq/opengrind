def halve_array(nums: list[int]) -> int:
    # Wrong on purpose: goes through the sorted numbers once and halves each one a single time.
    total = sum(nums)
    removed = 0.0
    ops = 0
    for x in sorted(nums, reverse=True):
        if removed >= total / 2:
            break
        removed += x / 2
        ops += 1
    return ops
