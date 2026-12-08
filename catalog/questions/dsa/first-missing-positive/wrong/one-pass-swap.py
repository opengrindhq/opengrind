def first_missing_positive(nums: list[int]) -> int:
    # Wrong on purpose: one swap per index, and a moved value is never looked at again.
    n = len(nums)
    for i in range(n):
        v = nums[i]
        if 1 <= v <= n and nums[v - 1] != v:
            nums[i], nums[v - 1] = nums[v - 1], nums[i]
    for i in range(n):
        if nums[i] != i + 1:
            return i + 1
    return n + 1
