MOD = 10**9 + 7


def number_of_sequence(n, sick):
    total = n - len(sick)
    fact = [1] * (total + 1)
    for i in range(1, total + 1):
        fact[i] = fact[i - 1] * i % MOD
    # Every way to line up the healthy people, allowed or not.
    ans = fact[total]
    start = 0
    # Each sick person closes the group of healthy people before them; n closes the last group.
    for end in sick + [n]:
        size = end - start
        line_ups = fact[size]
        allowed = 1
        if start > 0 and end < n and size > 0:
            # Wrong on purpose: the last one left has only one choice, but is counted as two.
            allowed = pow(2, size, MOD)
        # Of this group's line-ups, keep only the allowed ones. Dividing is multiplying by the inverse.
        ans = ans * pow(line_ups, MOD - 2, MOD) % MOD * allowed % MOD
        start = end + 1
    return ans
