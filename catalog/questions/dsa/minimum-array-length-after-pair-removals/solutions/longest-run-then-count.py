def min_length_after_removals(nums: list[int]) -> int:
    n = len(nums)
    # The list is sorted, so equal values sit side by side: find the longest such run.
    most = 1
    run = 1
    for i in range(1, n):
        run = run + 1 if nums[i] == nums[i - 1] else 1
        most = max(most, run)
    # Each removal takes one copy of the common value at most, so only the excess over the rest can remain.
    if 2 * most > n:
        return 2 * most - n
    return n % 2
