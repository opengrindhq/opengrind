def max_product(nums: list[int]) -> int:
    # Wrong on purpose: a new largest value replaces the old one without keeping the old one as second.
    best = second = 0
    for x in nums:
        if x > best:
            best = x
        elif x > second:
            second = x
    return (best - 1) * (second - 1)
