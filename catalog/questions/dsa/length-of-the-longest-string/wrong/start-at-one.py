def max_length(strings: list[str]) -> int:
    # Wrong on purpose: the best length starts at 1, so empty strings are overcounted.
    best = 1
    for s in strings:
        if len(s) > best:
            best = len(s)
    return best
