def max_gold(mine: list[list[int]]) -> int:
    # Wrong on purpose: the miner never changes row, so only straight-right moves are counted.
    best = [row[0] for row in mine]
    for c in range(1, len(mine[0])):
        best = [best[r] + mine[r][c] for r in range(len(mine))]
    return max(best)
