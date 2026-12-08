def max_length(nums: list[int]) -> int:
    primes = [2, 3, 5, 7]
    powers = []
    for v in nums:
        row = []
        for p in primes:
            x, e = v, 0
            while x % p == 0:
                x //= p
                e += 1
            row.append(e)
        powers.append(row)

    best = 0
    n = len(nums)
    for start in range(n):
        total = [0] * 4
        high = [0] * 4
        low = [100] * 4
        for end in range(start, n):
            balanced = True
            for k in range(4):
                e = powers[end][k]
                total[k] += e
                high[k] = max(high[k], e)
                low[k] = min(low[k], e)
                if total[k] != high[k] + low[k]:
                    balanced = False
            if balanced:
                best = max(best, end - start + 1)
    return best
