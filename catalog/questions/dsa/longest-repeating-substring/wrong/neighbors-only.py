def longest_repeating_substring(s: str) -> int:
    # Wrong on purpose: only compares each start with the start right after it.
    best = 0
    for i in range(len(s) - 1):
        k = 0
        while i + 1 + k < len(s) and s[i + k] == s[i + 1 + k]:
            k += 1
        best = max(best, k)
    return best
