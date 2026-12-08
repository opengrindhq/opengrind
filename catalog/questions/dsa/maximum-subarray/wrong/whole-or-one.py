def max_sub_array(nums: list[int]) -> int:
    # Wrong on purpose: only the whole list or one single number is considered.
    return max(sum(nums), max(nums))
