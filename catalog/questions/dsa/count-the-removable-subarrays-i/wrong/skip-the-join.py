def incremovable_subarray_count(nums: list[int]) -> int:
    # Wrong on purpose: each side is checked alone, and the two sides are never compared at the join.
    n = len(nums)
    p = 1
    while p < n and nums[p - 1] < nums[p]:
        p += 1
    s = n - 1
    while s > 0 and nums[s - 1] < nums[s]:
        s -= 1
    count = 0
    for l in range(min(p, n - 1) + 1):
        for r in range(l, n):
            if r + 1 >= s:
                count += 1
    return count
