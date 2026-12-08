def single_number(nums: list[int]) -> list[int]:
    total = 0
    for x in nums:
        total ^= x
    # total is the two singles combined, so it has a set bit where they differ.
    low = total & -total
    first = 0
    for x in nums:
        if x & low:
            first ^= x
    return [first, total ^ first]
