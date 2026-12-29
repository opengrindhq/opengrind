def min_operations(nums: list[int], nums_divide: list[int]) -> int:
    # Smallest value first: to keep a value as the smallest one, everything before it must be deleted.
    ordered = sorted(nums)
    deleted = 0
    for value in ordered:
        passed = 0
        for target in nums_divide:
            left = target % value
            if left != 0:
                break
            passed += 1
        if passed == len(nums_divide):
            return deleted
        deleted += 1
    return -1
