def min_swaps(nums: list[int]) -> int:
    n = len(nums)
    ones = sum(nums)
    if ones == 0:
        return 0
    inside = sum(nums[i] for i in range(ones))
    best = inside
    for start in range(1, n):
        # The window moves one step: one position joins at its end, and the one before its start leaves.
        end = (start + ones - 1) % n
        entering = nums[end]
        leaving = nums[start - 1]
        inside += entering - leaving
        best = max(best, inside)
    return ones - best
