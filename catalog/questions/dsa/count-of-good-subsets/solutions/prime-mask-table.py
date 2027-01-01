PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29]
MOD = 1_000_000_007


def prime_mask(v: int) -> int:
    """The primes of v, one bit for each. 0 when a prime divides v twice."""
    mask = 0
    for i, p in enumerate(PRIMES):
        if v % p == 0:
            v //= p
            if v % p == 0:
                return 0
            mask |= 1 << i
    return mask


def count_good_subsets(nums: list[int]) -> int:
    counts = [0] * 31
    for v in nums:
        counts[v] += 1
    ones = counts[1]

    # ways[used]: how many subsets so far use exactly the primes in used. A set not reached yet has no entry.
    ways = {0: 1}
    for v in range(2, 31):
        copies = counts[v]
        if copies == 0:
            continue
        m = prime_mask(v)
        square_free = m > 0
        if not square_free:
            continue
        for used, count in list(ways.items()):
            if used & m:
                continue
            joined = used | m
            added = count * copies
            ways[joined] = (ways.get(joined, 0) + added) % MOD

    total = (sum(ways.values()) - ways[0]) % MOD
    answer = total * pow(2, ones, MOD) % MOD
    return answer
