def longest_substring(s, k):
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    for ch in counts:
        if counts[ch] < k:
            # No valid substring can contain this letter, so cut the string at every copy of it.
            return max(longest_substring(piece, k) for piece in s.split(ch))
    return len(s)
