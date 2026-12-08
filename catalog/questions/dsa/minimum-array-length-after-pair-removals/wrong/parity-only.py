def min_length_after_removals(nums: list[int]) -> int:
    # Wrong on purpose: assumes every element can be paired off, ignoring a dominant value.
    return len(nums) % 2
