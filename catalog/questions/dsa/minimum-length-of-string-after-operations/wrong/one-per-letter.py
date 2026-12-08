def minimum_length(s):
    # Wrong on purpose: counts the distinct letters and never keeps a second copy.
    return len(set(s))
