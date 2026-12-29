def alternating_subarray(nums: list[int]) -> int:
    best = -1
    n = len(nums)
    for i in range(n - 1):
        # Walk right while each step is the one due: up by 1, down by 1, up by 1 and so on.
        length, step, j = 1, 1, i
        while j + 1 < n and nums[j + 1] - nums[j] == step:
            length += 1
            step = -step
            j += 1
        if length > 1:
            best = max(best, length)
    return best
