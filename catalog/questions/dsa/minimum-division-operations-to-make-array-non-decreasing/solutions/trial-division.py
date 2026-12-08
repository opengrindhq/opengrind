def smallest_factor(x):
    # Try divisors up to the square root; if none divides x, x is prime (or 1).
    d = 2
    while d * d <= x:
        if x % d == 0:
            return d
        d += 1
    return x


def min_operations(nums):
    spf = [smallest_factor(x) for x in nums]
    ops = 0
    nxt = max(nums)
    for x, s in zip(reversed(nums), reversed(spf)):
        if x <= nxt:
            nxt = x
        elif s <= nxt:
            ops += 1
            nxt = s
        else:
            return -1
    return ops
