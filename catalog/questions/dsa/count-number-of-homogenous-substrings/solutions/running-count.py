def count_homogenous(s: str) -> int:
    MOD = 1_000_000_007
    total = 0
    ending = 0  # how many uniform substrings end at the current letter
    for i, ch in enumerate(s):
        ending = ending + 1 if i > 0 and ch == s[i - 1] else 1
        total = (total + ending) % MOD
    return total
