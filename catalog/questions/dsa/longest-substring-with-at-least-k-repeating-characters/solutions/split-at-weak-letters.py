def longest_substring(s, k):
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    for weak in counts:
        if counts[weak] < k:
            # No valid substring can contain this letter, so cut the string at every copy of it.
            best = 0
            for piece in s.split(weak):
                best = max(best, longest_substring(piece, k))
            return best
    return len(s)
