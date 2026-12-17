def max_product(nums: list[int]) -> int:
    largest = smallest = best = nums[0]
    for i in range(1, len(nums)):
        x = nums[i]
        # A run ending here is x alone, or a run that ended just before, times x.
        from_largest = largest * x
        from_smallest = smallest * x
        # A negative x turns the smallest product into the largest, so both are kept.
        largest = max(x, from_largest, from_smallest)
        smallest = min(x, from_largest, from_smallest)
        best = max(best, largest)
    return best
