def reverse_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: sorts by value instead of reversing by position.
    return sorted(nums, reverse=True)
