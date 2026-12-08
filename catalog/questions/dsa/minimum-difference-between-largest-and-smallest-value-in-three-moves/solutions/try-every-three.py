from itertools import combinations


def min_difference(nums):
    best = None
    for changed in combinations(range(len(nums)), min(3, len(nums))):
        kept = [v for i, v in enumerate(nums) if i not in changed]
        gap = max(kept) - min(kept) if kept else 0
        if best is None or gap < best:
            best = gap
    return best
