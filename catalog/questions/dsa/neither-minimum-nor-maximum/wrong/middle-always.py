def find_non_min_or_max(nums: list[int]) -> int:
    # Wrong on purpose: returns the middle of the sorted list even when one or two numbers have none between them.
    ordered = sorted(nums)
    return ordered[len(ordered) // 2]
