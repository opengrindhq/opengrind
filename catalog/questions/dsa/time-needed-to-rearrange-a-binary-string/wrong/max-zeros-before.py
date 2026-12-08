def seconds_to_remove_occurrences(s):
    # Wrong on purpose: the largest number of zeros in front of any 1, with no waiting between 1s.
    best = 0
    zeros = 0
    for ch in s:
        if ch == "0":
            zeros += 1
        elif zeros:
            best = max(best, zeros)
    return best
