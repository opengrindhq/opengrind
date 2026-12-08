def first_missing_positive(nums: list[int]) -> int:
    n = len(nums)
    i = 0
    while i < n:
        v = nums[i]
        # A value that belongs elsewhere goes to its own index; anything else is left alone.
        if 1 <= v <= n and nums[v - 1] != v:
            nums[v - 1], nums[i] = v, nums[v - 1]
        else:
            i += 1
    for i in range(n):
        if nums[i] != i + 1:
            return i + 1
    return n + 1
