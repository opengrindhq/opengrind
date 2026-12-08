def max_distance(nums: list[int]) -> int:
    # Wrong on purpose: measure only the gap to the previous occurrence of each value.
    last = {}
    best = 0
    for i, x in enumerate(nums):
        if x in last:
            best = max(best, i - last[x])
        last[x] = i
    return best
