def find_g_c_d(nums: list[int]) -> int:
    a, b = min(nums), max(nums)
    while b != 0:
        a, b = b, a % b
    return a
