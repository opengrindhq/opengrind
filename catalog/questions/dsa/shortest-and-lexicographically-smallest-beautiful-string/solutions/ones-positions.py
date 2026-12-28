def shortest_beautiful_substring(s, k):
    ones = [i for i, ch in enumerate(s) if ch == "1"]
    best = ""
    for t in range(len(ones) - k + 1):
        # The candidate runs from the first one of this group to its last one.
        first = ones[t]
        last = ones[t + k - 1]
        cand = s[first:last + 1]
        size = len(cand)
        if best == "" or size < len(best) or (size == len(best) and cand < best):
            best = cand
    return best
