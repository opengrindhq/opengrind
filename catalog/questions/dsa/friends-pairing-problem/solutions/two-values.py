def count_pairings(n: int) -> int:
    MOD = 10**9 + 7
    prev, cur = 1, 1  # counts for 0 and 1 friends
    for k in range(2, n + 1):
        partners = k - 1  # who friend k could pair with
        ways = (cur + partners * prev) % MOD
        prev = cur
        cur = ways
    return cur
