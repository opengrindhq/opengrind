def min_element(nums: list[int]) -> int:
    # Wrong on purpose: the smallest number is picked before anything is replaced.
    rest = min(nums)
    total = 0
    while rest > 0:
        total += rest % 10
        rest //= 10
    return total
