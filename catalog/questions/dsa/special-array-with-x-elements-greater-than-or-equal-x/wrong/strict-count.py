def special_array(nums: list[int]) -> int:
    # Wrong on purpose: counts values strictly greater than x, so a value equal to x is left out.
    for x in range(len(nums) + 1):
        if sum(1 for v in nums if v > x) == x:
            return x
    return -1
