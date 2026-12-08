def minimum_operations(nums: list[int]) -> int:
    # Wrong on purpose: counts every extra copy anywhere in the array, not only those at the front.
    removed = len(nums) - len(set(nums))
    return (removed + 2) // 3
