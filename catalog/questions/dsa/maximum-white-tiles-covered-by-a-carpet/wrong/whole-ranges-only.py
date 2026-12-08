def maximum_white_tiles(tiles: list[list[int]], carpet_len: int) -> int:
    # Wrong on purpose: only ranges the carpet covers from end to end are counted, so a range it ends inside is lost.
    best = 0
    for start, _ in tiles:
        end = start + carpet_len - 1
        covered = sum(hi - lo + 1 for lo, hi in tiles if lo >= start and hi <= end)
        best = max(best, covered)
    return best
