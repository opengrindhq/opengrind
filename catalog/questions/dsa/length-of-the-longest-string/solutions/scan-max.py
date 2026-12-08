def max_length(strings: list[str]) -> int:
    best = 0
    for s in strings:
        if len(s) > best:
            best = len(s)
    return best
