def largest_magic_square(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    for side in range(min(m, n), 1, -1):
        for top in range(m - side + 1):
            for left in range(n - side + 1):
                bottom, right = top + side, left + side
                row_totals = [sum(grid[r][left:right]) for r in range(top, bottom)]
                col_totals = [sum(grid[r][c] for r in range(top, bottom)) for c in range(left, right)]
                main_total = sum(grid[top + t][left + t] for t in range(side))
                other_total = sum(grid[top + t][right - 1 - t] for t in range(side))
                diagonals = [main_total, other_total]
                target = row_totals[0]
                ok = all(total == target for total in row_totals + col_totals + diagonals)
                if ok:
                    return side
    return 1
