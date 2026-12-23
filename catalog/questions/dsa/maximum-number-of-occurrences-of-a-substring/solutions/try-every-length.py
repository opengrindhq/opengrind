def max_freq(s: str, max_letters: int, min_size: int, max_size: int) -> int:
    best = 0
    # Every allowed length gets its own full pass over the string.
    for size in range(min_size, max_size + 1):
        counts: dict[str, int] = {}
        for start in range(len(s) - size + 1):
            piece = s[start:start + size]
            distinct = len(set(piece))
            if distinct <= max_letters:
                counts[piece] = counts.get(piece, 0) + 1
                best = max(best, counts[piece])
    return best
