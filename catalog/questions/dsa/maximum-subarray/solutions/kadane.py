def max_sub_array(nums: list[int]) -> int:
    best = current = nums[0]
    for x in nums[1:]:
        # A run that ends here either extends the best run before it or starts fresh at this number.
        current = max(x, current + x)
        best = max(best, current)
    return best
