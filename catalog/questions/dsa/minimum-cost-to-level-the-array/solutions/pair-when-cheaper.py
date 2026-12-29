def min_cost_to_level(nums, cost1, cost2):
    n = len(nums)
    low, high = min(nums), max(nums)
    total = sum(nums)
    levels = {high, high + 1, high + 2}
    if n >= 3:
        # the first level where the lowest value needs no more than all the others together
        boundary = max(high, -((2 * low - total) // (n - 2)))
        levels |= {boundary - 1, boundary, boundary + 1, boundary + 2}
    levels = sorted(level for level in levels if level >= high)

    best = float("inf")
    for level in levels:
        need = n * level - total
        biggest = level - low
        rest = need - biggest
        pairs = min(need // 2, rest) if cost2 < 2 * cost1 else 0
        singles = need - 2 * pairs
        price = pairs * cost2 + singles * cost1
        best = min(best, price)
    return best % 1000000007
