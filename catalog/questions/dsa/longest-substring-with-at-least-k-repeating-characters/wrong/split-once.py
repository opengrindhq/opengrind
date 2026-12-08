# Wrong on purpose: splits at the first rare letter and takes the pieces whole, never splitting them again.
def longest_substring(s, k):
    counts = {}
    for ch in s:
        counts[ch] = counts.get(ch, 0) + 1
    for ch in counts:
        if counts[ch] < k:
            return max(whole_ok(piece, k) for piece in s.split(ch))
    return len(s)


def whole_ok(piece, k):
    if not piece:
        return 0
    counts = {}
    for ch in piece:
        counts[ch] = counts.get(ch, 0) + 1
    return len(piece) if min(counts.values()) >= k else 0
