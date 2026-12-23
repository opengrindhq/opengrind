def first_missing_positive(nums: list[int]) -> int:
    n = len(nums)
    i = 0
    while i < n:
        v = nums[i]
        # A value that belongs elsewhere goes to its own index; anything else is left alone.
        if 1 <= v <= n and nums[v - 1] != v:
            home = v - 1
            nums[i], nums[home] = nums[home], v
        else:
            i += 1
    for j in range(n):
        if nums[j] != j + 1:
            return j + 1
    return n + 1
