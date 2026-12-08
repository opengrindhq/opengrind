def maximum_length(s):
    # Wrong on purpose: a copy only counts when it doesn't overlap the one before it.
    blocks = {}
    i = 0
    while i < len(s):
        j = i
        while j < len(s) and s[j] == s[i]:
            j += 1
        blocks.setdefault(s[i], []).append(j - i)
        i = j
    best = -1
    for lengths in blocks.values():
        for k in range(1, max(lengths) + 1):
            if sum(length // k for length in lengths) >= 3:
                best = max(best, k)
    return best
