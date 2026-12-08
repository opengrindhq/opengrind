def diagonal_prime(nums):
    # Wrong on purpose: the other diagonal is never read.
    def is_prime(v):
        if v < 2:
            return False
        d = 2
        while d * d <= v:
            if v % d == 0:
                return False
            d += 1
        return True

    best = 0
    for i in range(len(nums)):
        v = nums[i][i]
        if v > best and is_prime(v):
            best = v
    return best
