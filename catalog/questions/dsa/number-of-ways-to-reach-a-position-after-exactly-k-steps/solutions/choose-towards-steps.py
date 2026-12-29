def number_of_ways(start_pos, end_pos, k):
    MOD = 10**9 + 7
    gap = abs(end_pos - start_pos)
    if gap > k or (k - gap) % 2 != 0:
        return 0
    # Steps towards the end: their count minus the steps away from the end equals the gap.
    towards = (k + gap) // 2
    num, den = 1, 1
    for i in range(towards):
        slots = k - i  # steps still free for this one
        num = num * slots % MOD
        den = den * (i + 1) % MOD
    return num * pow(den, MOD - 2, MOD) % MOD
