def pivot_array(nums: list[int], pivot: int) -> list[int]:
    # Wrong on purpose: the smaller values go first, and the equal and larger values are treated alike.
    smaller = [x for x in nums if x < pivot]
    rest = [x for x in nums if x >= pivot]
    return smaller + rest
