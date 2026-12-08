def count_max_or_subsets(nums: list[int]) -> int:
    # Wrong on purpose: a number that adds no new bit to the subset is treated as not allowed.
    target = 0
    for x in nums:
        target |= x
    count = 0
    n = len(nums)
    for mask in range(1, 1 << n):
        total, ok = 0, True
        for i in range(n):
            if (mask >> i) & 1:
                if (total | nums[i]) == total:
                    ok = False
                    break
                total |= nums[i]
        if ok and total == target:
            count += 1
    return count
