def find_g_c_d(nums: list[int]) -> int:
    low, high = min(nums), max(nums)
    for d in range(low, 0, -1):
        low_left = low % d
        high_left = high % d
        if low_left == 0 and high_left == 0:
            return d
    return 1
