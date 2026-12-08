def max_freq(s: str, max_letters: int, min_size: int, max_size: int) -> int:
    # Wrong on purpose: once a piece is counted, the next min_size starts are skipped for that piece.
    counts: dict[str, int] = {}
    free_from: dict[str, int] = {}
    best = 0
    for start in range(len(s) - min_size + 1):
        piece = s[start:start + min_size]
        if len(set(piece)) <= max_letters and start >= free_from.get(piece, 0):
            counts[piece] = counts.get(piece, 0) + 1
            free_from[piece] = start + min_size
            best = max(best, counts[piece])
    return best
