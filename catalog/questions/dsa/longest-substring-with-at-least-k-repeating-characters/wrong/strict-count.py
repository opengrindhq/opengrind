# Wrong on purpose: requires each letter to appear more than k times instead of at least k.
def longest_substring(s, k):
    best = 0
    for start in range(len(s)):
        counts = {}
        for end in range(start, len(s)):
            ch = s[end]
            counts[ch] = counts.get(ch, 0) + 1
            if min(counts.values()) > k:
                best = max(best, end - start + 1)
    return best
