def max_frequency(nums: list[int], k: int, num_operations: int) -> int:
    # Each number, and the lowest and highest value it can be moved to.
    targets = {v + d for v in nums for d in (-k, 0, k)}
    best = 0
    for target in targets:
        gaps = [abs(v - target) for v in nums]
        same = gaps.count(0)
        reachable = sum(1 for gap in gaps if gap <= k)
        moved = min(num_operations, reachable - same)
        total = same + moved
        best = max(best, total)
    return best
