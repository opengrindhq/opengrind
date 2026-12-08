from math import gcd

def mobius_table(limit):
    mu = [0] * (limit + 1)
    mu[1] = 1
    for i in range(1, limit + 1):
        for j in range(2 * i, limit + 1, i):
            mu[j] -= mu[i]
    return mu


def subsequence_pair_count(nums):
    n = len(nums)
    top = max(nums)
    freq = [0] * (top + 1)
    for x in nums:
        freq[x] += 1
    multiples = [0] * (top + 1)
    for d in range(1, top + 1):
        multiples[d] = sum(freq[d::d])
    pow2 = [1] * (n + 1)
    pow3 = [1] * (n + 1)
    for i in range(1, n + 1):
        pow2[i] = pow2[i - 1] * 2
        pow3[i] = pow3[i - 1] * 3
    mu = mobius_table(top)

    def pairs(a, b):
        ca, cb = multiples[a], multiples[b]
        l = a // gcd(a, b) * b
        both = multiples[l] if l <= top else 0
        ways = pow3[both] * pow2[ca - both] * pow2[cb - both]
        return ways - pow2[ca] - pow2[cb] + 1

    total = 0
    for g in range(1, top + 1):
        lim = top // g
        for k in range(1, lim + 1):
            if mu[k] == 0:
                continue
            for l in range(1, lim + 1):
                if mu[l] == 0:
                    continue
                total += mu[k] * mu[l] * pairs(g * k, g * l)
    return total
