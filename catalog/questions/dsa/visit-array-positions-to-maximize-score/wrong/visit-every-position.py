def max_score(nums, x):
    # Wrong on purpose: walks through every position in order, paying x at each parity change.
    total = nums[0]
    for prev, cur in zip(nums, nums[1:]):
        fee = x if prev % 2 != cur % 2 else 0
        total = total - fee + cur
    return total
