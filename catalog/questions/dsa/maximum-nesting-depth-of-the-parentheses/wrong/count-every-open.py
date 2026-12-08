def max_depth(s):
    # Wrong on purpose: counts every opening parenthesis, including pairs that never enclose each other.
    return s.count("(")
