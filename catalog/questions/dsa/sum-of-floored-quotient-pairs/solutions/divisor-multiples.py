MOD = 10**9 + 7


def sum_of_floored_pairs(nums):
    top = max(nums)
    count = [0] * (top + 2)
    for x in nums:
        count[x] += 1
    # at_least[m]: how many numbers are at least m
    at_least = [0] * (top + 2)
    for m in range(top, 0, -1):
        at_least[m] = at_least[m + 1] + count[m]
    total = 0
    for d in range(1, top + 1):
        if count[d] == 0:
            continue
        # Summing the quotient of every number by d counts, for each multiple m of d, the numbers at least m.
        s = 0
        for m in range(d, top + 1, d):
            s += at_least[m]
        total += count[d] * s
    return total % MOD
