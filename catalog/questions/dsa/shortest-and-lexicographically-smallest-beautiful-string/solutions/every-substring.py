def shortest_beautiful_substring(s, k):
    n = len(s)
    best = ""
    for start in range(n):
        # Every end that gives a substring with exactly k ones.
        ends = [end for end in range(start, n) if s[start:end + 1].count("1") == k]
        for end in ends:
            cand = s[start:end + 1]
            size = len(cand)
            if best == "" or size < len(best) or (size == len(best) and cand < best):
                best = cand
    return best
