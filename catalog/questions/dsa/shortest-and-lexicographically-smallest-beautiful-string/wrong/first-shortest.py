def shortest_beautiful_substring(s, k):
    # Wrong on purpose: keeps the first shortest window it meets and never compares windows of the same length.
    ones = [i for i, ch in enumerate(s) if ch == "1"]
    best = ""
    for t in range(len(ones) - k + 1):
        cand = s[ones[t]:ones[t + k - 1] + 1]
        if best == "" or len(cand) < len(best):
            best = cand
    return best
