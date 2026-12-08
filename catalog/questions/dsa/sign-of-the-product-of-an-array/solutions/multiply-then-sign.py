def array_sign(nums: list[int]) -> int:
    product = 1
    for x in nums:
        product *= x
    return (product > 0) - (product < 0)
