from bisect import bisect_left, bisect_right


def max_frequency(nums: list[int], k: int, num_operations: int) -> int:
    values = sorted(nums)
    # The best target is an existing value, or a point k away from one, where a window edge meets an element.
    targets = set()
    for v in values:
        targets.update((v - k, v, v + k))
    best = 0
    for target in targets:
        same = bisect_right(values, target) - bisect_left(values, target)
        reachable = bisect_right(values, target + k) - bisect_left(values, target - k)
        best = max(best, same + min(num_operations, reachable - same))
    return best
