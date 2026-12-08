def alternating_subarray(nums: list[int]) -> int:
    # Wrong on purpose: a run may start by going down as well as up.
    best = -1
    n = len(nums)
    for i in range(n - 1):
        if abs(nums[i + 1] - nums[i]) != 1:
            continue
        length, step, j = 2, nums[i + 1] - nums[i], i + 1
        while j + 1 < n and nums[j + 1] - nums[j] == -step:
            length += 1
            step = -step
            j += 1
        best = max(best, length)
    return best
