def alternating_subarray(nums: list[int]) -> int:
    best = -1
    n = len(nums)
    i = 0
    while i < n - 1:
        gap = nums[i + 1] - nums[i]
        if gap != 1:
            i += 1
            continue
        # A run starts here: the steps go up by 1, down by 1, up by 1 and so on.
        length, step, j = 2, -1, i + 1
        while j + 1 < n and nums[j + 1] - nums[j] == step:
            length += 1
            step = -step
            j += 1
        best = max(best, length)
        i = j
    return best
