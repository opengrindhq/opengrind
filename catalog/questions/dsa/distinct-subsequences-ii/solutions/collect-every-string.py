def distinct_subsequences(s: str) -> int:
    MOD = 10**9 + 7
    seen = {""}  # start with the empty string, so a letter alone has something to be added to
    for ch in s:
        made = {t + ch for t in seen}
        seen = seen | made  # a set keeps one copy of a string made twice
    return (len(seen) - 1) % MOD
