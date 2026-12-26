def reverse_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: sorts by size instead of reversing by place.
    return sorted(nums, reverse=True)
