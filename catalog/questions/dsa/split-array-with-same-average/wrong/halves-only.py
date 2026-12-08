def split_array_same_average(nums: list[int]) -> bool:
    # Wrong on purpose: only tries two groups with the same number of values.
    n = len(nums)
    total = sum(nums)
    half = n // 2
    if half == 0:
        return False
    reach = [0] * (half + 1)
    reach[0] = 1
    for i, x in enumerate(nums):
        for k in range(min(i + 1, half), 0, -1):
            reach[k] |= reach[k - 1] << x
    return (total * half) % n == 0 and ((reach[half] >> (total * half // n)) & 1) == 1
