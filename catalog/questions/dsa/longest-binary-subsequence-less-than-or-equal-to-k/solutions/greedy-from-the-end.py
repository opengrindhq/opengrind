def longest_subsequence(s, k):
    kept = 0
    value = 0
    for i in range(len(s) - 1, -1, -1):
        # A one kept now is worth two to the power of the characters kept after it. No weight past 2^31 can fit.
        weight = 1 << min(kept, 31)
        if s[i] == "0":
            # A zero adds length and no value, so it is always kept.
            kept += 1
        elif value + weight <= k:
            value += weight
            kept += 1
    return kept
