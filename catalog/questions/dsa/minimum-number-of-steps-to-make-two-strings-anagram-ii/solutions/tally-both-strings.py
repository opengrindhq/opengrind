def min_steps(s, t):
    counts = [0] * 26
    for ch in s:
        counts[ord(ch) - ord("a")] += 1
    for ch in t:
        counts[ord(ch) - ord("a")] -= 1
    # Each letter's gap is closed one step at a time, whichever string the step goes into.
    return sum(abs(c) for c in counts)
