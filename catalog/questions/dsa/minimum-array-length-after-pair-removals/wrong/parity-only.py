def min_length_after_removals(nums: list[int]) -> int:
    # Wrong on purpose: assumes every number finds a partner, even when one number fills more than half the list.
    return len(nums) % 2
