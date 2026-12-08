def array_sign(nums: list[int]) -> int:
    # Wrong on purpose: keeps the running product in 32 bits, wrapping on overflow.
    product = 1
    for x in nums:
        product = (product * x + 2**31) % 2**32 - 2**31
    return (product > 0) - (product < 0)
