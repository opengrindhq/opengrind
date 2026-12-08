def distinct_prime_factors(nums: list[int]) -> int:
    # Wrong on purpose: the sieve loop stops one short of the square root, so the square of that prime is never marked.
    top = max(nums)
    smallest = list(range(top + 1))
    for p in range(2, int(top**0.5)):
        if smallest[p] == p:
            for multiple in range(p * p, top + 1, p):
                if smallest[multiple] == multiple:
                    smallest[multiple] = p
    primes = set()
    for value in nums:
        while value > 1:
            p = smallest[value]
            primes.add(p)
            while value % p == 0:
                value //= p
    return len(primes)
