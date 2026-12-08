def delete_and_earn(nums):
    top = max(nums)
    points = [0] * (top + 1)
    for x in nums:
        points[x] += x
    # Best totals using values up to two back, and up to one back.
    two_back, one_back = 0, 0
    for v in range(1, top + 1):
        two_back, one_back = one_back, max(one_back, two_back + points[v])
    return one_back
