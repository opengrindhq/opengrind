def min_subsequence(nums: list[int]) -> list[int]:
    ordered = sorted(nums, reverse=True)
    return ordered[: (len(ordered) + 1) // 2]
