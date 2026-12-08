def largest_prime_factor(n: int) -> int:
    # Wrong on purpose: divides out small factors and forgets the leftover above 1.
    largest = -1
    d = 2
    while d * d <= n:
        while n % d == 0:
            largest = d
            n //= d
        d += 1
    return largest
