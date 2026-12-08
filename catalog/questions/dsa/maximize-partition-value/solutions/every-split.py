from itertools import combinations


def max_partition_value(nums: list[int], k: int) -> int:
    n = len(nums)
    best = None
    for cuts in combinations(range(1, n), k - 1):
        bounds = [0, *cuts, n]
        total = 0
        for a, b in zip(bounds, bounds[1:]):
            part = nums[a:b]
            total += sum(part) - min(part) + max(part)
        if best is None or total > best:
            best = total
    return best
