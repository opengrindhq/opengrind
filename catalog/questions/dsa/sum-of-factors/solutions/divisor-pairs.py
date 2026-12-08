def sum_of_factors(nums: list[int]) -> list[int]:
    result = []
    for x in nums:
        total = 0
        d = 1
        while d * d <= x:
            if x % d == 0:
                total += d
                if d != x // d:
                    total += x // d
            d += 1
        result.append(total)
    return result
