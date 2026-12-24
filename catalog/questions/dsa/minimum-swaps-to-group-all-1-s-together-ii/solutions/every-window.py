def min_swaps(nums: list[int]) -> int:
    # Count the ones in every place the block could go, from scratch each time.
    n = len(nums)
    ones = sum(nums)
    best = 0
    for start in range(n):
        inside = 0
        for j in range(ones):
            i = (start + j) % n
            inside += nums[i]
        best = max(best, inside)
    return ones - best
