def max_gold(mine: list[list[int]]) -> int:
    n = len(mine)
    m = len(mine[0])
    best = [mine[r][0] for r in range(n)]  # a path that ends in the first column is just that cell
    for c in range(1, m):
        before = best  # the totals of the column before
        best = []
        for r in range(n):
            up, down = r - 1, r + 1
            largest = before[r]  # the largest total among the cells that can move into this one
            if up >= 0:
                largest = max(largest, before[up])
            if down < n:
                largest = max(largest, before[down])
            best.append(largest + mine[r][c])
    return max(best)
