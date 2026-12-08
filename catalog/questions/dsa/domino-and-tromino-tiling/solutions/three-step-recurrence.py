def num_tilings(n: int) -> int:
    MOD = 10**9 + 7
    if n <= 2:
        return [1, 1, 2][n]
    # The counts for widths i - 3, i - 2 and i - 1, starting at i = 3.
    three_back, two_back, one_back = 1, 1, 2
    for _ in range(3, n + 1):
        three_back, two_back, one_back = two_back, one_back, (2 * one_back + three_back) % MOD
    return one_back
