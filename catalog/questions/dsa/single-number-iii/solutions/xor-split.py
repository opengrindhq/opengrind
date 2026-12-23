def single_number(nums: list[int]) -> list[int]:
    total = 0
    for value in nums:
        total ^= value  # a pair cancels itself out
    low = total & -total  # the lowest place where the two singles differ
    first = 0
    for value in nums:
        if value & low:
            first ^= value  # only the group that has the bit
    second = total ^ first
    return [first, second]
