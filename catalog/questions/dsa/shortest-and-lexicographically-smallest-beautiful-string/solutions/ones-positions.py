def shortest_beautiful_substring(s, k):
    ones = [i for i, ch in enumerate(s) if ch == "1"]
    best = ""
    for t in range(len(ones) - k + 1):
        # The candidate runs from the first one of this window to its last one.
        cand = s[ones[t]:ones[t + k - 1] + 1]
        if best == "" or len(cand) < len(best) or (len(cand) == len(best) and cand < best):
            best = cand
    return best
