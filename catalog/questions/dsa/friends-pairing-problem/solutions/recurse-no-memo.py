def count_pairings(n: int) -> int:
    MOD = 10**9 + 7
    if n <= 1:
        return 1
    return (count_pairings(n - 1) + (n - 1) * count_pairings(n - 2)) % MOD
