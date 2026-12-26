def consecutive_numbers_sum(n: int) -> int:
    # Take every 2 out; the 2s do not change the count.
    while n % 2 == 0:
        n //= 2
    # Count the divisors of what is left, using each prime's exponent.
    count = 1
    p = 3
    while p * p <= n:
        exponent = 0
        while n % p == 0:
            n //= p
            exponent += 1
        count *= exponent + 1
        p += 2
    if n > 1:
        count *= 2
    return count
