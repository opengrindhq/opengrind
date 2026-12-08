def maximum_triplet_value(nums: list[int]) -> int:
    best = 0
    best_diff = 0   # largest nums[i] - nums[j] over pairs seen so far
    largest = 0     # largest value seen so far
    for x in nums:
        best = max(best, best_diff * x)
        best_diff = max(best_diff, largest - x)
        largest = max(largest, x)
    return best
