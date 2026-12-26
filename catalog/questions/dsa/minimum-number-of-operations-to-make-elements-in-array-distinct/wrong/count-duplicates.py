def minimum_operations(nums: list[int]) -> int:
    # Wrong on purpose: counts the extra copies, as if a step could take only those.
    removed = len(nums) - len(set(nums))
    return (removed + 2) // 3
