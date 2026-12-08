PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29]
MOD = 1_000_000_007


def prime_mask(v: int) -> int:
    mask = 0
    for i, p in enumerate(PRIMES):
        if v % p == 0:
            v //= p
            if v % p == 0:
                return 0
            mask |= 1 << i
    return mask


def count_good_subsets(nums: list[int]) -> int:
    # Wrong on purpose: equal values are merged first, so two copies of a value count as one.
    nums = list(set(nums))
    ones = nums.count(1)
    counts = [0] * 31
    for v in nums:
        counts[v] += 1
    ways = [0] * (1 << len(PRIMES))
    ways[0] = 1
    for v in range(2, 31):
        m = prime_mask(v)
        if m == 0 or counts[v] == 0:
            continue
        for mask in range(len(ways) - 1, -1, -1):
            if (mask & m) == 0 and ways[mask]:
                ways[mask | m] = (ways[mask | m] + ways[mask] * counts[v]) % MOD
    total = sum(ways[1:]) % MOD
    return total * pow(2, ones, MOD) % MOD
