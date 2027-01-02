def best_ends_minus_middle(nums: list[int]) -> int:
    prefix = [0]  # prefix[j] is the sum of everything before position j
    for x in nums:
        prefix.append(prefix[-1] + x)
    # The first element alone, which is also the first start to carry.
    best = nums[0]
    best_start = nums[0] + prefix[1]
    for j in range(1, len(nums)):
        brings = best_start - prefix[j]  # the carried start, minus the middle
        value = max(nums[j], brings + nums[j])  # alone, or with the carried start
        best = max(best, value)
        start_value = nums[j] + prefix[j + 1]
        best_start = max(best_start, start_value)  # only after scoring, so no element pairs with itself
    return best
