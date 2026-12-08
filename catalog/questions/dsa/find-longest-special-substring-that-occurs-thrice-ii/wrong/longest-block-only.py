def maximum_length(s):
    # Wrong on purpose: only the single longest block of each letter is used, so copies from other blocks are ignored.
    longest = {}
    i = 0
    while i < len(s):
        j = i
        while j < len(s) and s[j] == s[i]:
            j += 1
        longest[s[i]] = max(longest.get(s[i], 0), j - i)
        i = j
    best = -1
    for length in longest.values():
        if length - 2 >= 1:
            best = max(best, length - 2)
    return best
