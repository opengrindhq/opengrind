def find_l_h_s(nums: list[int]) -> int:
    # Wrong on purpose: only pairs that include the most common value are tried.
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    popular = max(counts, key=lambda v: counts[v])
    best = 0
    for other in (popular - 1, popular + 1):
        if other in counts:
            best = max(best, counts[popular] + counts[other])
    return best
