def min_steps(s, t):
    # Wrong on purpose: only counts the letters s has more of, as if every step went into t.
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord("a")] += 1
    for ch in t:
        counts[ord(ch) - ord("a")] -= 1
    return sum(c for c in counts if c > 0)
