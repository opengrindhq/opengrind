def can_split_after_removal(nums: list[int]) -> bool:
    # Wrong on purpose: an empty side counts as a split, so a remainder that sums to zero always passes.
    n = len(nums)
    for r in range(n):
        rest = nums[:r] + nums[r + 1:]
        total = sum(rest)
        if total % 2:
            continue
        run = 0
        for v in rest:
            if 2 * run == total:
                return True
            run += v
        if 2 * run == total:
            return True
    return False
