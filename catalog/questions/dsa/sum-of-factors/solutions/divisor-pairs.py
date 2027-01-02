def sum_of_factors(nums: list[int]) -> list[int]:
    result = []
    for x in nums:
        total = 0
        d = 1
        while d * d <= x:
            remainder = x % d
            if remainder == 0:
                partner = x // d
                total += d
                if d != partner:
                    total += partner
            d += 1
        result.append(total)
    return result
