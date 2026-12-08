def min_subarray(nums: list[int], p: int) -> int:
    n = len(nums)
    total = sum(nums)
    if total % p == 0:
        return 0
    best = -1
    for start in range(n):
        removed = 0
        for end in range(start, n):
            removed += nums[end]
            length = end - start + 1
            if length < n and (total - removed) % p == 0 and (best == -1 or length < best):
                best = length
    return best
