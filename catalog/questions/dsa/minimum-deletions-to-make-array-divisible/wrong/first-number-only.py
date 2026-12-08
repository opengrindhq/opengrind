def min_operations(nums: list[int], nums_divide: list[int]) -> int:
    # Wrong on purpose: checks the kept value against the first number of nums_divide only.
    target = nums_divide[0]
    deleted = 0
    for value in sorted(nums):
        if target % value == 0:
            return deleted
        deleted += 1
    return -1
