def distinct_subsequences(s: str) -> int:
    MOD = 10**9 + 7
    total = 0
    for _ in s:
        total = (2 * total + 1) % MOD
    return total
