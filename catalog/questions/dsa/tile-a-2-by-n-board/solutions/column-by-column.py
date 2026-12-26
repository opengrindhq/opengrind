def count_tilings(n):
    MOD = 10**9 + 7
    # The counts for the two widths before `width`. A board with no columns has one covering: no dominoes.
    two_back, one_back = 1, 1
    for width in range(2, n + 1):
        # The last column is a vertical domino (one column fewer) or ends a horizontal pair (two fewer).
        ways = (one_back + two_back) % MOD
        two_back = one_back
        one_back = ways
    return one_back
