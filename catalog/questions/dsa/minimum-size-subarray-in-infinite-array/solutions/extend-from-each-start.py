def min_size_subarray(nums: list[int], target: int) -> int:
    n = len(nums)
    best = -1
    for start in range(n):
        total = 0
        length = 0
        while total < target:
            total += nums[(start + length) % n]
            length += 1
        if total == target and (best == -1 or length < best):
            best = length
    return best
