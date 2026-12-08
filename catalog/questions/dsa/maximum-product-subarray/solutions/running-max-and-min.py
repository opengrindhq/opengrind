def max_product(nums: list[int]) -> int:
    largest = smallest = best = nums[0]
    for x in nums[1:]:
        # A negative value swaps the roles of the largest and smallest running products.
        candidates = (x, largest * x, smallest * x)
        largest = max(candidates)
        smallest = min(candidates)
        best = max(best, largest)
    return best
