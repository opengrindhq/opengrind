def min_cost(nums: list[int]) -> int:
    # Wrong on purpose: among the first three, the two smallest always go, and the largest stays in front.
    rest = list(nums)
    total = 0
    while len(rest) >= 3:
        window = rest[:3]
        low, middle, high = sorted(window)
        total += middle
        rest = [high] + rest[3:]
    if rest:
        total += max(rest)
    return total
