def min_element(nums: list[int]) -> int:
    # Wrong on purpose: a new value with two digits is replaced again.
    best = 9
    for x in nums:
        while x > 9:
            total = 0
            while x > 0:
                total += x % 10
                x //= 10
            x = total
        best = min(best, x)
    return best
