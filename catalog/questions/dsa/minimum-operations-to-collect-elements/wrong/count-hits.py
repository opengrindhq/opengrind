def min_operations(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts every element from 1 to k, so a repeated value is counted again.
    hits = 0
    for ops, x in enumerate(reversed(nums), start=1):
        if x <= k:
            hits += 1
        if hits == k:
            return ops
    return len(nums)
