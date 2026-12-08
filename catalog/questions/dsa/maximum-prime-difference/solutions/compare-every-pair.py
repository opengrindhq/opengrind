def maximum_prime_difference(nums: list[int]) -> int:
    # is_prime[v] is True for the primes up to 100.
    is_prime = [False, False] + [True] * 99
    for d in range(2, 11):
        if is_prime[d]:
            for multiple in range(d * d, 101, d):
                is_prime[multiple] = False
    positions = [i for i, v in enumerate(nums) if is_prime[v]]
    best = 0
    for a in positions:
        for b in positions:
            best = max(best, abs(a - b))
    return best
