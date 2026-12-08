def find_valid_split(nums: list[int]) -> int:
    # Wrong on purpose: a prime also blocks the cut right after its last position.
    primes = [p for p in range(2, 1001) if all(p % q for q in range(2, int(p ** 0.5) + 1))]
    first, last = {}, {}
    for i, x in enumerate(nums):
        for p in primes:
            if p * p > x:
                break
            if x % p == 0:
                first.setdefault(p, i)
                last[p] = i
                while x % p == 0:
                    x //= p
        if x > 1:
            first.setdefault(x, i)
            last[x] = i
    diff = [0] * (len(nums) + 2)
    for p, lo in first.items():
        hi = last[p]
        if lo < hi:
            diff[lo] += 1
            diff[hi + 1] -= 1
    blocked = 0
    for i in range(len(nums) - 1):
        blocked += diff[i]
        if blocked == 0:
            return i
    return -1
