def array_nesting(nums: list[int]) -> int:
    # Wrong on purpose: keeps stepping only while the value is bigger than the position.
    best = 0
    for start in range(len(nums)):
        size = 1
        x = start
        while nums[x] > x:
            x = nums[x]
            size += 1
        best = max(best, size)
    return best
