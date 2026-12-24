def num_identical_pairs(nums):
    seen = {}
    pairs = 0
    for value in nums:
        before = seen.get(value, 0)  # each earlier copy makes one pair with this one
        pairs += before
        seen[value] = before + 1
    return pairs
