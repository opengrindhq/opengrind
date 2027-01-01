def count_two_prime_divisors(n: int) -> int:
    answer = 0
    for k in range(2, n + 1):
        primes = []
        rest = k
        p = 2
        while p * p <= rest:
            if rest % p == 0:
                primes.append(p)
                while rest % p == 0:
                    rest //= p
            p += 1
        if rest > 1:
            # No smaller prime divides what is left, so it is prime too.
            primes.append(rest)
        if len(primes) == 2:
            answer += 1
    return answer
