def max_distance(nums: list[int]) -> int:
    first: dict[int, int] = {}
    best = 0
    for i, value in enumerate(nums):
        if value in first:
            start = first[value]  # never overwritten, so this is the earliest copy
            gap = i - start
            best = max(best, gap)
        else:
            first[value] = i
    return best
