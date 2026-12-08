def max_sum_div_three(nums: list[int]) -> int:
    # Wrong on purpose: prefer dropping one number with the right remainder over dropping two smaller ones.
    total = sum(nums)
    r = total % 3
    if r == 0:
        return total
    singles = sorted(x for x in nums if x % 3 == r)
    if singles:
        return total - singles[0]
    pair = sorted(x for x in nums if x % 3 == 3 - r)
    if len(pair) >= 2:
        return total - pair[0] - pair[1]
    return 0
