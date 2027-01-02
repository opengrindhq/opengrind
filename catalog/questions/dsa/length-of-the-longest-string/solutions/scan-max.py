def max_length(strings: list[str]) -> int:
    best = 0  # no string is shorter than an empty one
    for s in strings:
        length = len(s)
        if length > best:
            best = length
    return best
