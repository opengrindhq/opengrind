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
            kept = total - removed  # the sum of the values left over
            leftover = kept % p
            length = end - start + 1
            works = length < n and leftover == 0  # never the whole list
            if works and (best == -1 or length < best):
                best = length
    return best
