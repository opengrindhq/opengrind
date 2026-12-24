def min_moves2(nums: list[int]) -> int:
    ordered = sorted(nums)
    middle = len(ordered) // 2
    target = ordered[middle]  # as many positions before it as after, or one more before
    total = 0
    for x in ordered:
        walk = abs(x - target)
        total += walk
    return total
