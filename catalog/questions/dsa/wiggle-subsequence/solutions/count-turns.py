def wiggle_max_length(nums):
    # The longest zigzag so far with a rise last, with a fall last, and of either kind.
    up = 1
    down = 1
    longest = 1
    for i in range(1, len(nums)):
        before = nums[i - 1]
        now = nums[i]
        if now > before:
            up = down + 1
        elif now < before:
            down = up + 1
        longest = max(up, down)
    return longest
