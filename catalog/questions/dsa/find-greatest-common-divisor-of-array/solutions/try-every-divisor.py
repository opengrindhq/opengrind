def find_g_c_d(nums: list[int]) -> int:
    low, high = min(nums), max(nums)
    for d in range(low, 0, -1):
        if low % d == 0 and high % d == 0:
            return d
    return 1
