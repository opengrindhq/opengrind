def diagonal_prime(nums):
    # Wrong on purpose: the divisor loop never runs for 1, so 1 is taken as prime.
    def is_prime(v):
        d = 2
        while d * d <= v:
            if v % d == 0:
                return False
            d += 1
        return True

    n = len(nums)
    best = 0
    for i in range(n):
        for col in (i, n - 1 - i):
            v = nums[i][col]
            if v > best and is_prime(v):
                best = v
    return best
