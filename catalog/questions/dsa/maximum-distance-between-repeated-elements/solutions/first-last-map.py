def max_distance(nums: list[int]) -> int:
    first = {}
    best = 0
    for i, x in enumerate(nums):
        if x in first:
            best = max(best, i - first[x])
        else:
            first[x] = i
    return best
