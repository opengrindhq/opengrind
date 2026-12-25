def maximum_triplet_value(nums: list[int]) -> int:
    best = 0
    best_diff = 0   # largest nums[i] - nums[j] over the pairs seen so far
    largest = 0     # largest number seen so far
    for x in nums:
        value = best_diff * x       # x as the third number
        best = max(best, value)
        diff = largest - x          # x as the second number
        best_diff = max(best_diff, diff)
        largest = max(largest, x)   # x as the first number, for later
    return best
