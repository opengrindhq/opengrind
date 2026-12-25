def find_g_c_d(nums: list[int]) -> int:
    a, b = min(nums), max(nums)
    while b != 0:
        left = a % b
        a, b = b, left
    return a
