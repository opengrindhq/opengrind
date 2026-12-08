def split_array_same_average(nums: list[int]) -> bool:
    # Wrong on purpose: the target total is rounded down when k * total does not divide evenly by n.
    n = len(nums)
    total = sum(nums)
    half = n // 2
    reach = [0] * (half + 1)
    reach[0] = 1
    for i, x in enumerate(nums):
        for k in range(min(i + 1, half), 0, -1):
            reach[k] |= reach[k - 1] << x
    return any((reach[k] >> (total * k // n)) & 1 for k in range(1, half + 1))
