def find_non_min_or_max(nums: list[int]) -> int:
    # Wrong on purpose: always returns the middle value of the sorted list, even when there is no middle to return.
    ordered = sorted(nums)
    return ordered[len(ordered) // 2]
