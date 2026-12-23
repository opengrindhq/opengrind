def remove_duplicates(nums: list[int]) -> list[int]:
    # Wrong on purpose: compares each value with the one before it, but index -1 wraps to the last value.
    kept: list[int] = []
    for i in range(len(nums)):
        value, before = nums[i], nums[i - 1]
        if value != before:
            kept.append(value)
    return kept
