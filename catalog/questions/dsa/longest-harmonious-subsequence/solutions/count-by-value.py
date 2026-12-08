def find_l_h_s(nums: list[int]) -> int:
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    best = 0
    for x, c in counts.items():
        if x + 1 in counts:
            best = max(best, c + counts[x + 1])
    return best
