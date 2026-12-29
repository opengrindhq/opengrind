def min_switching_path_sum(grid1, grid2, switch_cost):
    rows, cols = len(grid1), len(grid1[0])
    INF = 10**9  # more than any path can cost

    def walk(r, c, side):
        # The smallest cost from this cell to the end, standing in grid 1 or 2, counting both cells.
        value = grid1[r][c] if side == 1 else grid2[r][c]
        if r == rows - 1 and c == cols - 1:
            total = value  # the end: nothing left to add
            return total
        other = 2 if side == 1 else 1
        stay = switched = INF
        if r + 1 < rows:
            move = "down"
            stay = walk(r + 1, c, side)
            move = "switch, down"
            switched = switch_cost + walk(r + 1, c, other)
        if c + 1 < cols:
            move = "right"
            stay = min(stay, walk(r, c + 1, side))
            move = "switch, right"
            switched = min(switched, switch_cost + walk(r, c + 1, other))
        best = min(stay, switched)
        total = value + best
        return total

    answer = walk(0, 0, 1)
    return answer
