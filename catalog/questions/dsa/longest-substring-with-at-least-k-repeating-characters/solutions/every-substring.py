def longest_substring(s, k):
    best = 0
    for start in range(len(s)):
        counts = {}
        longest = 0  # the longest valid substring that begins at start
        for end in range(start, len(s)):
            ch = s[end]
            counts[ch] = counts.get(ch, 0) + 1
            if min(counts.values()) >= k:
                longest = end - start + 1
        best = max(best, longest)
    return best
