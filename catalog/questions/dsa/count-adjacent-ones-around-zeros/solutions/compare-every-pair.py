def count_adjacent_ones(grid: list[list[int]]) -> int:
    n, m = len(grid), len(grid[0])
    zeros = [(r, c) for r in range(n) for c in range(m) if grid[r][c] == 0]
    ones = [(r, c) for r in range(n) for c in range(m) if grid[r][c] == 1]
    total = 0
    for i in range(len(zeros)):
        for j in range(len(ones)):
            r1, c1 = zeros[i]
            r2, c2 = ones[j]
            down = abs(r1 - r2)
            across = abs(c1 - c2)
            gap = down + across
            if gap == 1:
                total += 1
    return total
