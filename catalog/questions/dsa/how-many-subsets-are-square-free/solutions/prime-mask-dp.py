PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29]
MOD = 1_000_000_007


def square_free_subsets(nums: list[int]) -> int:
    counts = [0] * 31
    for v in nums:
        counts[v] += 1
    values = [v for v in range(2, 31) if counts[v] > 0]
    # A prime that divides no value never needs a bit.
    primes = [p for p in PRIMES if any(v % p == 0 for v in values)]
    ways = [0] * (1 << len(primes))
    ways[0] = 1
    for v in values:
        mask = 0
        square_free = True
        for i, p in enumerate(primes):
            if v % (p * p) == 0:
                square_free = False
                break
            if v % p == 0:
                mask |= 1 << i
        if not square_free:
            continue
        # Only one copy of v can be picked, since copies share every prime; each copy is a separate choice.
        for used in range(len(ways)):
            if (used & mask) == 0:
                ways[used | mask] = (ways[used | mask] + ways[used] * counts[v]) % MOD
    total = sum(ways) % MOD
    with_ones = total * pow(2, counts[1], MOD) % MOD
    answer = (with_ones - 1) % MOD
    return answer
