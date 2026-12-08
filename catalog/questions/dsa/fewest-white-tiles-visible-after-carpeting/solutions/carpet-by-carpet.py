def minimum_white_tiles(floor: str, num_carpets: int, carpet_len: int) -> int:
    n = len(floor)
    white = [1 if tile == "1" else 0 for tile in floor]
    # best[i]: fewest visible white tiles among the first i tiles, with the carpets placed so far.
    best = [0] * (n + 1)
    for i in range(n):
        best[i + 1] = best[i] + white[i]
    for _ in range(num_carpets):
        nxt = [0] * (n + 1)
        for i in range(1, n + 1):
            # Tile i - 1 stays showing, or a carpet ends on it and starts carpet_len tiles back.
            nxt[i] = min(nxt[i - 1] + white[i - 1], best[max(0, i - carpet_len)])
        best = nxt
    return best[n]
