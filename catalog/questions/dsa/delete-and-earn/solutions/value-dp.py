def delete_and_earn(nums: list[int]) -> int:
    top = max(nums)
    points = [0] * (top + 1)
    for x in nums:
        points[x] += x
    # The best totals from the values up to two back, and up to one back.
    two_back, one_back = 0, 0
    for v in range(1, top + 1):
        take = two_back + points[v]  # taking v rules out v - 1
        skip = one_back
        two_back, one_back = one_back, max(take, skip)
    return one_back
