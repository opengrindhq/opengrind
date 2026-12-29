from bisect import bisect_left, bisect_right


def max_frequency(nums: list[int], k: int, num_operations: int) -> int:
    values = sorted(nums)
    # Each number, and the lowest and highest value it can be moved to.
    targets = {v + d for v in values for d in (-k, 0, k)}
    best = 0
    for target in targets:
        low, high = target - k, target + k
        first = bisect_left(values, low)  # where the values in reach begin
        past = bisect_right(values, high)  # just after the last value in reach
        reachable = past - first
        same = bisect_right(values, target) - bisect_left(values, target)
        moved = min(num_operations, reachable - same)
        total = same + moved
        best = max(best, total)
    return best
