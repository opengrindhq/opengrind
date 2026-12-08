def num_identical_pairs(nums):
    seen = {}
    pairs = 0
    for value in nums:
        pairs += seen.get(value, 0)
        seen[value] = seen.get(value, 0) + 1
    return pairs
