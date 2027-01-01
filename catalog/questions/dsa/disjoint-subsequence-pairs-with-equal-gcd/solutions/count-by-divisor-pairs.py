from math import lcm

MOD = 1_000_000_007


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
    # multiples[d] is how many positions hold a multiple of d.
    multiples = [0] * (top + 1)
    for d in range(1, top + 1):
        multiples[d] = sum(freq[d::d])
    pow2 = [1] * (n + 1)
    pow3 = [1] * (n + 1)
    for i in range(1, n + 1):
        pow2[i] = pow2[i - 1] * 2 % MOD
        pow3[i] = pow3[i - 1] * 3 % MOD
    mu = mobius_table(top)

    def pairs(a, b):
        # Disjoint picks, the first from multiples of a and the second from multiples of b, both non-empty.
        shared = lcm(a, b)
        ca, cb, both = multiples[a], multiples[b], multiples[shared] if shared <= top else 0
        ways = pow3[both] * pow2[ca - both] % MOD * pow2[cb - both] % MOD
        return (ways - pow2[ca] - pow2[cb] + 1) % MOD

    total = 0
    for g in range(1, top + 1):
        lim = top // g
        for k in range(1, lim + 1):
            if mu[k] == 0:
                continue
            for l in range(1, lim + 1):
                if mu[l] == 0:
                    continue
                a, b, sign = g * k, g * l, mu[k] * mu[l]
                part = pairs(a, b)
                total += sign * part
    return total % MOD
