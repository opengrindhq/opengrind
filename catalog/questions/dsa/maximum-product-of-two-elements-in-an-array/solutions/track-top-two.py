def max_product(nums: list[int]) -> int:
    best = second = 0
    for x in nums:
        if x > best:
            second = best
            best = x
        elif x > second:
            second = x
    product = (best - 1) * (second - 1)
    return product
