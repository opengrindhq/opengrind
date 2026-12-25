def count_max_or_subsets(nums: list[int]) -> int:
    # Wrong on purpose: a subset is refused when one of its numbers adds no new bit.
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
