def maximum_white_tiles(tiles: list[list[int]], carpet_len: int) -> int:
    tiles = sorted(tiles)
    n = len(tiles)
    # whole[k] is the number of white tiles in the first k ranges.
    whole = [0] * (n + 1)
    for k, (lo, hi) in enumerate(tiles):
        whole[k + 1] = whole[k] + hi - lo + 1
    best = 0
    reach = 0  # the first range the carpet does not cover from end to end
    for i, (start, _) in enumerate(tiles):
        end = start + carpet_len - 1
        reach = max(reach, i)
        while reach < n and tiles[reach][1] <= end:
            reach += 1
        full = whole[reach] - whole[i]  # white tiles in the ranges covered from end to end
        part = 0  # white tiles reached in the next range
        if reach < n and tiles[reach][0] <= end:
            part = end - tiles[reach][0] + 1
        covered = full + part
        best = max(best, covered)
    return best
