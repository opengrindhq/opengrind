def min_operations(nums):
    # Each number's smallest prime factor: the first divisor from 2 up that works.
    factors = []
    for j in range(len(nums)):
        value = nums[j]
        d = 2
        while d * d <= value and value % d != 0:
            d += 1
        # No divisor up to the square root means value is prime (or 1).
        factor = d if d * d <= value else value
        factors.append(factor)
    ops = 0
    limit = max(nums)
    for i in range(len(nums) - 1, -1, -1):
        x = nums[i]
        small = factors[i]
        if x <= limit:
            limit = x
        elif small <= limit:
            ops += 1
            limit = small
        else:
            return -1
    return ops
