def longest_subsequence(s, k):
    kept = 0
    value = 0
    for ch in reversed(s):
        if ch == "0":
            # A zero adds length and no value, so it is always kept.
            kept += 1
        elif kept < 31 and value + (1 << kept) <= k:
            # A one kept now is worth two to the power of the characters kept after it.
            value += 1 << kept
            kept += 1
    return kept
