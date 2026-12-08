def sum_of_factors(nums: list[int]) -> list[int]:
    # Wrong on purpose: adds both halves of every divisor pair, so a square root is counted twice.
    result = []
    for x in nums:
        total = 0
        d = 1
        while d * d <= x:
            if x % d == 0:
                total += d + x // d
            d += 1
        result.append(total)
    return result
