def max_frequency(nums: list[int], k: int, num_operations: int) -> int:
    best = 0
    for target in {v + d for v in nums for d in (-k, 0, k)}:
        same = sum(1 for v in nums if v == target)
        reachable = sum(1 for v in nums if target - k <= v <= target + k)
        best = max(best, same + min(num_operations, reachable - same))
    return best
