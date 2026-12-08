def linear_search(nums: list[int], target: int) -> int:
    # Wrong on purpose: returns the length when nothing matches.
    for i, value in enumerate(nums):
        if value == target:
            return i
    return len(nums)
