def distinct_prime_factors(nums: list[int]) -> int:
    top = max(nums)
    # smallest[v] starts as v and becomes the smallest prime factor once a prime marks it.
    smallest = list(range(top + 1))
    for p in range(2, int(top**0.5) + 1):
        if smallest[p] == p:
            for multiple in range(p * p, top + 1, p):
                if smallest[multiple] == multiple:
                    smallest[multiple] = p
    primes = set()
    for value in nums:
        left = value
        while left > 1:
            p = smallest[left]
            primes.add(p)
            while left % p == 0:
                left //= p
    return len(primes)
