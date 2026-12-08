PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29]
MOD = 1_000_000_007


def square_free_subsets(nums: list[int]) -> int:
    counts = [0] * 31
    for v in nums:
        counts[v] += 1
    ways = [0] * (1 << len(PRIMES))
    ways[0] = 1
    for v in range(2, 31):
        if counts[v] == 0:
            continue
        mask = 0
        square_free = True
        for i, p in enumerate(PRIMES):
            if v % (p * p) == 0:
                square_free = False
                break
            if v % p == 0:
                mask |= 1 << i
        if not square_free:
            continue
        # Only one copy of v can be picked, since copies share every prime; each copy is a separate choice.
        for used in range(len(ways) - 1, -1, -1):
            if (used & mask) == 0:
                ways[used | mask] = (ways[used | mask] + ways[used] * counts[v]) % MOD
    total = sum(ways) % MOD
    return (total * pow(2, counts[1], MOD) - 1) % MOD
