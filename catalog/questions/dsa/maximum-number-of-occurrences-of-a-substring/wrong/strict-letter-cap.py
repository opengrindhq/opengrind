def max_freq(s: str, max_letters: int, min_size: int, max_size: int) -> int:
    # Wrong on purpose: a piece at exactly max_letters different letters is thrown away.
    counts: dict[str, int] = {}
    best = 0
    for start in range(len(s) - min_size + 1):
        piece = s[start:start + min_size]
        if len(set(piece)) < max_letters:
            counts[piece] = counts.get(piece, 0) + 1
            best = max(best, counts[piece])
    return best
