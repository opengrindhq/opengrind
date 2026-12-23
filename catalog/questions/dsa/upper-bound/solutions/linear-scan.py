def upper_bound(nums: list[int], x: int) -> int:
    for i, value in enumerate(nums):
        if value > x:
            return i
    return len(nums)
