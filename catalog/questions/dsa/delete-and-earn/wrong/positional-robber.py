def delete_and_earn(nums):
    two_back, one_back = 0, 0
    for x in sorted(nums):
        two_back, one_back = one_back, max(one_back, two_back + x)
    return one_back
