def num_identical_pairs(nums):
    # Wrong on purpose: every number that appears more than once counts as a single pair.
    counts = {}
    for value in nums:
        counts[value] = counts.get(value, 0) + 1
    return sum(1 for count in counts.values() if count >= 2)
