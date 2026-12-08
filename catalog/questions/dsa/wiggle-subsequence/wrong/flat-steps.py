def wiggle_max_length(nums):
    # Wrong on purpose: a step of zero is counted as a change of direction.
    count = 1
    prev = 0
    for i in range(1, len(nums)):
        diff = nums[i] - nums[i - 1]
        sign = (diff > 0) - (diff < 0)
        if sign != prev:
            count += 1
            prev = sign
    return count
