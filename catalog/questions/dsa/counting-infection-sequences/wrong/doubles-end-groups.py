MOD = 10**9 + 7


def number_of_sequence(n, sick):
    total = n - len(sick)
    fact = [1] * (total + 1)
    for i in range(1, total + 1):
        fact[i] = fact[i - 1] * i % MOD
    groups = [sick[0], n - 1 - sick[-1]]
    groups += [b - a - 1 for a, b in zip(sick, sick[1:])]
    ans = fact[total]
    for size in groups:
        ans = ans * pow(fact[size], MOD - 2, MOD) % MOD
    # Wrong on purpose: every group, including the two at the ends, is treated as open on both sides.
    for size in groups:
        if size > 0:
            ans = ans * pow(2, size - 1, MOD) % MOD
    return ans
