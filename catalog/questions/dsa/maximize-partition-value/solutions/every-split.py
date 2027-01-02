from itertools import combinations


def max_partition_value(nums: list[int], k: int) -> int:
    n = len(nums)
    best = None
    # Each cut is the position where a new part starts.
    for cuts in combinations(range(1, n), k - 1):
        bounds = [0, *cuts, n]
        values = []
        for a, b in zip(bounds, bounds[1:]):
            part = nums[a:b]
            total, lo, hi = sum(part), min(part), max(part)
            values.append(total - lo + hi)
        together = sum(values)
        if best is None or together > best:
            best = together
    return best
