def is_interleave(s1, s2, s3):
    # Wrong on purpose: only checks that the letters match, ignoring the order inside each string.
    return sorted(s1 + s2) == sorted(s3)
