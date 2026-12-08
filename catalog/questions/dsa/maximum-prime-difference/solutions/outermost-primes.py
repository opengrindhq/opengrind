def maximum_prime_difference(nums: list[int]) -> int:
    # is_prime[v] is True for the primes up to 100.
    is_prime = [False, False] + [True] * 99
    for d in range(2, 11):
        if is_prime[d]:
            for multiple in range(d * d, 101, d):
                is_prime[multiple] = False
    first = next(i for i, v in enumerate(nums) if is_prime[v])
    last = next(i for i in range(len(nums) - 1, -1, -1) if is_prime[nums[i]])
    return last - first
