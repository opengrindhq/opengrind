def longest_subsequence(s, k):
    # Wrong on purpose: builds the number from the front, keeping each character that still fits.
    value = 0
    kept = 0
    for i in range(len(s)):
        grown = value * 2 + int(s[i])
        if grown <= k:
            value = grown
            kept += 1
    return kept
