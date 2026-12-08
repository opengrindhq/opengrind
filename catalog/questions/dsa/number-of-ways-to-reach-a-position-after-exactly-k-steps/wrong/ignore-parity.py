def number_of_ways(start_pos, end_pos, k):
    # Wrong on purpose: the parity check is missing, so an odd gap still gets a count.
    MOD = 10**9 + 7
    gap = abs(end_pos - start_pos)
    if gap > k:
        return 0
    towards = (k + gap) // 2
    num, den = 1, 1
    for i in range(towards):
        num = num * (k - i) % MOD
        den = den * (i + 1) % MOD
    return num * pow(den, MOD - 2, MOD) % MOD
