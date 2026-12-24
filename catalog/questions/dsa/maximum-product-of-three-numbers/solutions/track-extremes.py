def maximum_product(nums: list[int]) -> int:
    top = [float("-inf")] * 3   # the three largest values, biggest first
    low = [float("inf")] * 2    # the two smallest values, smallest first
    for x in nums:
        if x > top[0]:
            top = [x, top[0], top[1]]
        elif x > top[1]:
            top = [top[0], x, top[1]]
        elif x > top[2]:
            top[2] = x
        if x < low[0]:
            low = [x, low[0]]
        elif x < low[1]:
            low[1] = x
    right = top[0] * top[1] * top[2]
    both = low[0] * low[1] * top[0]
    return max(right, both)
