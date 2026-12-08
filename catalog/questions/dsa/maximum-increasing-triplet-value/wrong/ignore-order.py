def maximum_increasing_triplet_value(nums: list[int]) -> int:
    # Wrong on purpose: uses the largest earlier and later values without checking their order against the middle.
    n = len(nums)
    NEG = -(1 << 62)
    suffix = [NEG] * (n + 1)
    for k in range(n - 1, -1, -1):
        suffix[k] = max(suffix[k + 1], nums[k])
    best = NEG
    prefix = NEG
    for j in range(n):
        if prefix != NEG and suffix[j + 1] != NEG:
            best = max(best, prefix - nums[j] + suffix[j + 1])
        prefix = max(prefix, nums[j])
    return best
