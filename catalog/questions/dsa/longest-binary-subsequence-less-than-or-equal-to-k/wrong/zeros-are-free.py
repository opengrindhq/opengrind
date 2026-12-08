def longest_subsequence(s, k):
    # Wrong on purpose: treats zeros as free, so a one's weight counts only the ones kept after it.
    kept = 0
    ones = 0
    value = 0
    for ch in reversed(s):
        if ch == "0":
            kept += 1
        elif ones < 31 and value + (1 << ones) <= k:
            value += 1 << ones
            ones += 1
            kept += 1
    return kept
