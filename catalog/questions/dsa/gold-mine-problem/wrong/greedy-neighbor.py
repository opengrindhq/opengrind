def max_gold(mine: list[list[int]]) -> int:
    # Wrong on purpose: start at the richest cell of the first column, then always step to the richest cell in reach.
    n = len(mine)
    m = len(mine[0])
    r = max(range(n), key=lambda i: mine[i][0])
    total = mine[r][0]
    for c in range(1, m):
        options = [rr for rr in (r - 1, r, r + 1) if 0 <= rr < n]
        r = max(options, key=lambda rr: mine[rr][c])
        total += mine[r][c]
    return total
