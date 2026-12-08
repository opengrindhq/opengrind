def upper_bound(nums: list[int], x: int) -> int:
    # Wrong on purpose: returns the first index whose value is at least x.
    for i, value in enumerate(nums):
        if value >= x:
            return i
    return len(nums)
