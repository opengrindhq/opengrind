def longest_dup_substring(s):
    # Wrong on purpose: only compares each position with the one right after it.
    best = ""
    for i in range(len(s) - 1):
        k = 0
        while i + 1 + k < len(s) and s[i + k] == s[i + 1 + k]:
            k += 1
        if k > len(best):
            best = s[i:i + k]
    return best
