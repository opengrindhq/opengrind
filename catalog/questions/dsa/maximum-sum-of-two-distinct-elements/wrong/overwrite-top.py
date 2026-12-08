def max_distinct_pair_sum(nums: list[int]) -> int:
    # Wrong on purpose: when a new biggest arrives, the old biggest is dropped instead of moved to second place.
    first = max(nums[0], nums[1])
    second = min(nums[0], nums[1])
    for x in nums[2:]:
        if x > first:
            first = x
        elif x > second:
            second = x
    return first + second
