def distinct_prime_factors(nums: list[int]) -> int:
    primes = set()
    for value in nums:
        left = value
        pieces = []
        divisor = 2
        while left > 1:
            if left % divisor == 0:
                pieces.append(divisor)
                left //= divisor
            else:
                divisor += 1
        primes.update(pieces)
    return len(primes)
