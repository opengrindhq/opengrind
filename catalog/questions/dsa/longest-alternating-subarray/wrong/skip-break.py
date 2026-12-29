def alternating_subarray(nums: list[int]) -> int:
    # Wrong on purpose: after a run ends, the scan restarts one value past the run's last value,
    # missing a run that begins on that last value.
    best = -1
    n = len(nums)
    i = 0
    while i < n - 1:
        gap = nums[i + 1] - nums[i]
        if gap != 1:
            i += 1
            continue
        length, step, j = 2, -1, i + 1
        while j + 1 < n and nums[j + 1] - nums[j] == step:
            length += 1
            step = -step
            j += 1
        best = max(best, length)
        i = j + 1
    return best
