def min_moves2(nums: list[int]) -> int:
    ordered = sorted(nums)
    target = ordered[len(ordered) // 2]
    return sum(abs(x - target) for x in ordered)
