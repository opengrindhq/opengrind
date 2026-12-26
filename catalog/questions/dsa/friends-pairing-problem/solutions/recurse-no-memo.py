def count_pairings(n: int) -> int:
    MOD = 10**9 + 7
    if n <= 1:
        return 1  # nobody: do nothing. One friend: single.
    ways = 0
    for group in (1, 2):  # the last friend is single, or in a pair
        choices = 1 if group == 1 else n - 1  # a pair needs a partner
        left = n - group
        rest = count_pairings(left)
        total = (ways + choices * rest) % MOD
        ways = total
    return ways
