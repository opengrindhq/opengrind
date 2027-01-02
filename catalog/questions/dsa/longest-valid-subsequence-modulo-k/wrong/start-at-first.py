def maximum_length(nums: list[int], k: int) -> int:
    # Wrong on purpose: every chain starts at the first value, so a better one that starts later is missed.
    best = 1
    for target in range(k):
        last = nums[0]
        length = 1
        for v in nums[1:]:
            if (last + v) % k == target:
                last = v
                length += 1
        best = max(best, length)
    return best
