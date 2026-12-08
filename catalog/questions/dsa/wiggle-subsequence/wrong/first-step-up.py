def wiggle_max_length(nums):
    # Wrong on purpose: the count starts as if the first step went up, so a rise at the start is never counted.
    count = 1
    prev = 1
    for i in range(1, len(nums)):
        diff = nums[i] - nums[i - 1]
        sign = (diff > 0) - (diff < 0)
        if sign != 0 and sign != prev:
            count += 1
            prev = sign
    return count
