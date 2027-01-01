def min_element(nums: list[int]) -> int:
    best = float("inf")
    for x in nums:
        total = 0
        rest = x
        while rest > 0:
            digit = rest % 10
            total += digit
            rest //= 10
        best = min(best, total)
    return best
