def distinct_subsequences(s: str) -> int:
    MOD = 10**9 + 7
    seen = {""}
    for ch in s:
        seen |= {t + ch for t in seen}
    return (len(seen) - 1) % MOD
