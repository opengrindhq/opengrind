def diagonal_prime(nums):
    def is_prime(v):
        if v < 2:
            return False
        d = 2
        while d * d <= v:
            if v % d == 0:
                return False
            d += 1
        return True

    n = len(nums)
    best = 0
    for i in range(n):
        mirror = n - 1 - i
        a = nums[i][i]
        b = nums[i][mirror]
        if a > best and is_prime(a):
            best = a
        if b > best and is_prime(b):
            best = b
    return best
