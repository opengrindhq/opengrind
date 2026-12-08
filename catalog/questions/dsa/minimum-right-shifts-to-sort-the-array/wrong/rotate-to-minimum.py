def minimum_right_shifts(nums: list[int]) -> int:
    # Wrong on purpose: brings the smallest value to the front and never checks the rest is in order.
    n = len(nums)
    i = nums.index(min(nums))
    return (n - i) % n
