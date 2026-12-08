def max_distinct_pair_sum(nums: list[int]) -> int:
    first = max(nums[0], nums[1])
    second = min(nums[0], nums[1])
    for i in range(2, len(nums)):
        x = nums[i]
        if x > first:
            second = first
            first = x
        elif x > second:
            second = x
    return first + second
