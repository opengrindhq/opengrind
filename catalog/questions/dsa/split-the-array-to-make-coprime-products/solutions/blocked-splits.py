def prime_factors(value: int, primes: list[int]) -> list[int]:
    found = []
    for d in primes:
        if d * d > value:
            break
        if value % d == 0:
            found.append(d)
            while value % d == 0:
                value //= d
    # What is left has no factor up to its square root, so it is 1 or a prime.
    if value > 1:
        found.append(value)
    return found


def find_valid_split(nums: list[int]) -> int:
    # Primes up to 1000 are enough to factor every value up to 10^6.
    primes = [p for p in range(2, 1001) if all(p % q for q in range(2, int(p ** 0.5) + 1))]
    first, last = {}, {}
    for i, x in enumerate(nums):
        factors = prime_factors(x, primes)
        for p in factors:
            if p not in first:
                first[p] = i
            last[p] = i
    # A prime blocks the cuts from its first position up to, but not including, its last position.
    diff = [0] * (len(nums) + 1)
    for prime, lo in first.items():
        hi = last[prime]
        if lo < hi:
            diff[lo] += 1
            diff[hi] -= 1
    blocked = 0
    for cut in range(len(nums) - 1):
        blocked += diff[cut]
        if blocked == 0:
            return cut
    return -1
