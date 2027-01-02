def max_length(strings: list[str]) -> int:
    # Wrong on purpose: each length is compared with the string before it, not with the best so far.
    best = 0
    previous = 0
    for s in strings:
        length = len(s)
        if length > previous:
            best = length
        previous = length
    return best
