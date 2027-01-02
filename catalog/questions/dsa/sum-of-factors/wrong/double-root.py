def sum_of_factors(nums: list[int]) -> list[int]:
    # Wrong on purpose: adds d and its partner every time, so a factor that is its own partner is counted twice.
    result = []
    for x in nums:
        total = 0
        d = 1
        while d * d <= x:
            remainder = x % d
            if remainder == 0:
                partner = x // d
                total += d + partner
            d += 1
        result.append(total)
    return result
