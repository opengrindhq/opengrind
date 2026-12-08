def min_space_wasted_k_resizing(nums, k):
    # Wrong on purpose: resize at the k times where the need rises the most, then size each stretch by its largest need.
    n = len(nums)
    rises = sorted(range(1, n), key=lambda t: nums[t] - nums[t - 1], reverse=True)[:k]
    cuts = sorted([0] + rises + [n])
    total = 0
    for a, b in zip(cuts, cuts[1:]):
        block = nums[a:b]
        total += max(block) * len(block) - sum(block)
    return total
