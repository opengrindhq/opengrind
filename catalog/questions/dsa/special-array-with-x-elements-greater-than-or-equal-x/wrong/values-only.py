def special_array(nums: list[int]) -> int:
    # Wrong on purpose: only tries x values that appear in nums.
    for x in sorted(set(nums)):
        if sum(1 for v in nums if v >= x) == x:
            return x
    return -1
