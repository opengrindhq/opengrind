def longest_near_match(s: str, t: str) -> int:
    # Wrong on purpose: any single mismatch is allowed, ignoring the vowel and consonant rule.
    best = 0
    for i in range(len(s)):
        for j in range(len(t)):
            k, used = 0, False
            while i + k < len(s) and j + k < len(t):
                if s[i + k] != t[j + k]:
                    if used:
                        break
                    used = True
                k += 1
            best = max(best, k)
    return best
