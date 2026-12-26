def minimum_length(s):
    # Wrong on purpose: keeps one copy of every letter, but an even count can't fall below two.
    return len(set(s))
