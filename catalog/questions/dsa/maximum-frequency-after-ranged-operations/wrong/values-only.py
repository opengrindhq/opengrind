from bisect import bisect_left, bisect_right


def max_frequency(nums: list[int], k: int, num_operations: int) -> int:
    # Wrong on purpose: the target must already be a value in nums.
    values = sorted(nums)
    best = 0
    for target in set(values):
        low, high = target - k, target + k
        same = bisect_right(values, target) - bisect_left(values, target)
        reachable = bisect_right(values, high) - bisect_left(values, low)
        total = same + min(num_operations, reachable - same)
        best = max(best, total)
    return best
