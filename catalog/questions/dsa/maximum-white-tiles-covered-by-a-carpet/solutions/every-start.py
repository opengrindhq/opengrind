def maximum_white_tiles(tiles: list[list[int]], carpet_len: int) -> int:
    best = 0
    for start, _ in tiles:
        end = start + carpet_len - 1
        covered = 0
        for lo, hi in tiles:
            if hi < start or lo > end:
                continue
            covered += min(hi, end) - max(lo, start) + 1
        best = max(best, covered)
    return best
