def diagonal_prime(nums):
    def is_prime(v):
        if v < 2:
            return False
        for d in range(2, v):
            if v % d == 0:
                return False
        return True

    n = len(nums)
    best = 0
    for i in range(n):
        for col in (i, n - 1 - i):
            v = nums[i][col]
            if v > best and is_prime(v):
                best = v
    return best
