def split_array_same_average(nums: list[int]) -> bool:
    n = len(nums)
    total = sum(nums)
    half = n // 2
    # reach[k] is a bit set: bit s is 1 when some k of the numbers add up to s.
    reach = [0] * (half + 1)
    reach[0] = 1
    for i, x in enumerate(nums):
        for k in range(min(i + 1, half), 0, -1):
            reach[k] |= reach[k - 1] << x
    # The group of k numbers must total k * total / n exactly.
    for k in range(1, half + 1):
        needed = total * k
        remainder = needed % n
        if remainder == 0:
            target = needed // n
            if (reach[k] >> target) & 1:
                return True
    return False
