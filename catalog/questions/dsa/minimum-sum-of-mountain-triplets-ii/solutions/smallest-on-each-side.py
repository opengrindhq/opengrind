def minimum_sum(nums: list[int]) -> int:
    n = len(nums)
    none = 10**18
    # smallest_after[k] is the smallest value from position k to the end, or none past the end.
    smallest_after = [none] * (n + 1)
    for k in range(n - 1, -1, -1):
        smallest_after[k] = min(nums[k], smallest_after[k + 1])
    best = none
    smallest_before = none
    for j in range(n):
        if smallest_before < nums[j] and smallest_after[j + 1] < nums[j]:
            best = min(best, smallest_before + nums[j] + smallest_after[j + 1])
        smallest_before = min(smallest_before, nums[j])
    return -1 if best == none else best
