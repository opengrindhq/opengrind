def nth_super_ugly_number(n: int, primes: list[int]) -> int:
    count = 0
    x = 0
    while count < n:
        x += 1
        rest = x
        for prime in primes:
            while rest % prime == 0:
                rest //= prime
        if rest == 1:
            count += 1
    return x
