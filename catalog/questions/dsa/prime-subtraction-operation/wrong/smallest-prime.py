def prime_sub_operation(nums: list[int]) -> bool:
    limit = 1000
    is_prime = [True] * (limit + 1)
    is_prime[0] = is_prime[1] = False
    for i in range(2, int(limit**0.5) + 1):
        if is_prime[i]:
            for j in range(i * i, limit + 1, i):
                is_prime[j] = False
    primes = [i for i in range(2, limit + 1) if is_prime[i]]

    prev = 0
    for x in nums:
        chosen = None
        for p in primes:
            if p < x and x - p > prev:
                chosen = p
                break
        if chosen is not None:
            x -= chosen
        if x <= prev:
            return False
        prev = x
    return True
