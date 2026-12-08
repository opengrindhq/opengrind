def distinct_subsequences(s: str) -> int:
    MOD = 10**9 + 7
    # Strings already counted that end with each letter.
    ends = [0] * 26
    for ch in s:
        # Every string counted so far, plus the empty one, gains this letter. That covers all
        # strings ending in it, including the old ones, so the old count is replaced.
        ends[ord(ch) - ord("a")] = (sum(ends) + 1) % MOD
    return sum(ends) % MOD
