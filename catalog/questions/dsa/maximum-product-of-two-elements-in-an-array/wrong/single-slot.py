def max_product(nums: list[int]) -> int:
    # Wrong on purpose: a second copy of the largest value is never taken as the second value.
    best = second = 0
    for x in nums:
        if x > best:
            second = best
            best = x
        elif second < x < best:
            second = x
    return (best - 1) * (second - 1)
