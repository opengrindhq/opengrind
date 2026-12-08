MOD = 10**9 + 7


def number_of_sequence(n, sick):
    total = n - len(sick)
    fact = [1] * (total + 1)
    for i in range(1, total + 1):
        fact[i] = fact[i - 1] * i % MOD
    # The healthy people form groups: one before the first sick person, one after the last,
    # and one between each pair of neighbouring sick people.
    groups = [sick[0], n - 1 - sick[-1]]
    groups += [b - a - 1 for a, b in zip(sick, sick[1:])]
    ans = fact[total]
    for size in groups:
        ans = ans * pow(fact[size], MOD - 2, MOD) % MOD
    # A group with sick people on both sides can fill from either end: two choices per member after the first.
    for a, b in zip(sick, sick[1:]):
        gap = b - a - 1
        if gap > 0:
            ans = ans * pow(2, gap - 1, MOD) % MOD
    return ans
