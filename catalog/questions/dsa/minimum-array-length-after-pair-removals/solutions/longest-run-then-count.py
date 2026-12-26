def min_length_after_removals(nums: list[int]) -> int:
    n = len(nums)
    # The list is sorted, so copies of a number sit side by side: find the longest run.
    most = 1
    run = 1
    for i in range(1, n):
        run = run + 1 if nums[i] == nums[i - 1] else 1
        most = max(most, run)
    # A pair takes away at most one copy of the most common number, so each copy needs one of the others.
    if 2 * most > n:
        return 2 * most - n
    return n % 2
