def array_nesting(nums: list[int]) -> int:
    # Wrong on purpose: only follows the set that starts at position 0.
    size = 0
    x = 0
    while True:
        x = nums[x]
        size += 1
        if x == 0:
            break
    return size
