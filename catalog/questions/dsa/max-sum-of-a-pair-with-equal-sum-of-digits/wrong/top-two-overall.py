def maximum_sum(nums):
    ordered = sorted(nums, reverse=True)
    if len(ordered) < 2:
        return -1
    a, b = ordered[0], ordered[1]
    if sum(int(d) for d in str(a)) == sum(int(d) for d in str(b)):
        return a + b
    return -1
