def max_distance(nums: list[int]) -> int:
    first: dict[int, int] = {}
    best = 0
    for i, value in enumerate(nums):
        if value not in first:
            first[value] = i  # written once, so it stays the earliest copy
        start = first[value]
        gap = i - start  # 0 when this is the first copy
        best = max(best, gap)
    return best
