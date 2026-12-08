def single_number(nums: list[int]) -> list[int]:
    # Wrong on purpose: assumes the two singles differ in their last bit.
    total = 0
    for x in nums:
        total ^= x
    odd = 0
    for x in nums:
        if x & 1:
            odd ^= x
    return [odd, total ^ odd]
