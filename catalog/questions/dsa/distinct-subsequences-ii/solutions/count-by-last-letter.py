def distinct_subsequences(s: str) -> int:
    MOD = 10**9 + 7
    # ends[k] is how many different strings so far end with letter k (a is 0).
    ends = [0] * 26
    for ch in s:
        k = ord(ch) - ord("a")
        total = (sum(ends) + 1) % MOD  # every string so far, plus the empty one
        # Each of them gains this letter. That makes every string ending in it, the old ones
        # included, so the old count is replaced.
        ends[k] = total
    return sum(ends) % MOD
