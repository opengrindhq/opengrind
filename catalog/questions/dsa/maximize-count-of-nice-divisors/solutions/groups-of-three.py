def max_nice_divisors(prime_factors: int) -> int:
    mod = 10**9 + 7
    k = prime_factors
    if k <= 3:
        return k
    # threes: how many primes get the power 3. last: what the leftover factors multiply the count by.
    if k % 3 == 0:
        threes, last = k // 3, 1
    elif k % 3 == 1:
        # One left over: with one of the threes it makes 4, which beats 3 * 1.
        threes, last = (k - 4) // 3, 4
    else:
        threes, last = k // 3, 2
    # The same as Python's built-in pow(3, threes, mod), written out.
    result, base = 1, 3
    copies = threes
    while copies > 0:
        if copies % 2 == 1:
            result = result * base % mod
        base = base * base % mod
        copies //= 2
    total = result * last % mod
    return total
