def count_pairings(n: int) -> int:
    MOD = 10**9 + 7
    prev, cur = 1, 1  # counts for 0 and 1 friends
    for k in range(2, n + 1):
        prev, cur = cur, (cur + (k - 1) * prev) % MOD
    return cur
