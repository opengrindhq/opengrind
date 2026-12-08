def number_of_arithmetic_slices(nums: list[int]) -> int:
    # ways[i][d]: runs of two or more values that end at position i with step d.
    ways = [dict() for _ in nums]
    total = 0
    for i in range(len(nums)):
        for j in range(i):
            d = nums[i] - nums[j]
            extend = ways[j].get(d, 0)
            total += extend
            # Each run ending at j with step d grows by nums[i]; the pair (j, i) is a new run of two.
            ways[i][d] = ways[i].get(d, 0) + extend + 1
    return total
