def minimum_white_tiles(floor: str, num_carpets: int, carpet_len: int) -> int:
    n = len(floor)
    white = [1 if tile == "1" else 0 for tile in floor]
    # bare[i]: white tiles among the first i tiles, with no carpet down.
    bare = [0] * (n + 1)
    for i in range(1, n + 1):
        bare[i] = bare[i - 1] + white[i - 1]
    # best[i]: fewest visible white tiles among the first i tiles, with the carpets placed so far.
    best = bare
    for carpet in range(1, num_carpets + 1):
        nxt = [0] * (n + 1)
        for i in range(1, n + 1):
            tile = white[i - 1]
            leave = nxt[i - 1] + tile       # no carpet on the last of the i tiles
            start = max(0, i - carpet_len)  # a carpet ends on it: the tiles before the carpet
            cover = best[start]
            fewest = min(leave, cover)
            nxt[i] = fewest
        best = nxt
    return best[n]
