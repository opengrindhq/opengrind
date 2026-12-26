def is_three(n):
    # Wrong on purpose: only the divisors up to the square root are counted, never their partners.
    count = 0
    for d in range(1, n + 1):
        if d * d <= n and n % d == 0:
            count += 1
    return count == 3
