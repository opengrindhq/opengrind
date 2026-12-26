def minimum_difference(nums):
    # Wrong on purpose: biggest first, each to the lighter group that still has room.
    n = len(nums) // 2
    first, second = [], []
    sum_a = sum_b = 0
    order = sorted(nums, reverse=True)
    for x in order:
        if len(first) == n:
            second.append(x)
            sum_b += x
        elif len(second) == n:
            first.append(x)
            sum_a += x
        elif sum_a <= sum_b:
            first.append(x)
            sum_a += x
        else:
            second.append(x)
            sum_b += x
    return abs(sum_a - sum_b)
