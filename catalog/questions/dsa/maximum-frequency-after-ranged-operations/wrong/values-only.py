from bisect import bisect_left, bisect_right


def max_frequency(nums: list[int], k: int, num_operations: int) -> int:
    # Wrong on purpose: the target must already be a value in nums.
    values = sorted(nums)
    best = 0
    for target in set(values):
        same = bisect_right(values, target) - bisect_left(values, target)
        reachable = bisect_right(values, target + k) - bisect_left(values, target - k)
        best = max(best, same + min(num_operations, reachable - same))
    return best
