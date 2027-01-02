def min_operations(nums: list[int]) -> int:
    rising = sorted(set(nums))
    costs = []
    for levels in (rising, rising[::-1]):  # never going down, then never going up
        best = [0] * len(levels)  # best[j]: fewest moves so far, with no number past levels[j]
        for x in nums:
            for j, level in enumerate(levels):
                above = best[j]
                moves = abs(level - x)
                ending = above + moves  # x ends exactly on this level
                best[j] = ending
                if j > 0 and best[j - 1] < ending:
                    best[j] = best[j - 1]  # x ends on an earlier level
        costs.append(best[-1])
    return min(costs)
