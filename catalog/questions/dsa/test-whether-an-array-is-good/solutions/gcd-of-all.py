def is_good_array(nums: list[int]) -> bool:
    common = 0
    for x in nums:
        a, b = x, common
        while b > 0:
            times = a // b
            left = a - times * b
            a, b = b, left
        common = a
    return common == 1
