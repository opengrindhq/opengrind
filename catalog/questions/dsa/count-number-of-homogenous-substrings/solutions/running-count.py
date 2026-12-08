def count_homogenous(s: str) -> int:
    MOD = 1_000_000_007
    total = 0
    run = 0  # how many uniform substrings end at the current letter
    for i, ch in enumerate(s):
        run = run + 1 if i > 0 and ch == s[i - 1] else 1
        total = (total + run) % MOD
    return total
