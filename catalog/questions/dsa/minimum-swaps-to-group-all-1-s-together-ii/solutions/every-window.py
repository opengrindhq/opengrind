def min_swaps(nums: list[int]) -> int:
    n = len(nums)
    ones = sum(nums)
    if ones == 0:
        return 0
    best = 0
    for start in range(n):
        held = sum(nums[(start + j) % n] for j in range(ones))
        best = max(best, held)
    return ones - best
