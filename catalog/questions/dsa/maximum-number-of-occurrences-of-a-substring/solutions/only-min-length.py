def max_freq(s: str, max_letters: int, min_size: int, max_size: int) -> int:
    # Only the smallest allowed length is checked: a qualifying longer piece starts with a shorter one
    # that also qualifies, and that shorter piece occurs at least as often.
    counts: dict[str, int] = {}
    best = 0
    for start in range(len(s) - min_size + 1):
        piece = s[start:start + min_size]
        distinct = len(set(piece))
        if distinct <= max_letters:
            counts[piece] = counts.get(piece, 0) + 1
            best = max(best, counts[piece])
    return best
