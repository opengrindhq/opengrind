def get_biggest_three(grid):
    m, n = len(grid), len(grid[0])
    sums = set()
    for r in range(m):
        for c in range(n):
            sums.add(grid[r][c])
            k = 1
            while r - k >= 0 and r + k < m and c - k >= 0 and c + k < n:
                top, bottom, left, right = r - k, r + k, c - k, c + k
                total = 0
                # Walk the four sides at once, clockwise. Each side starts on a corner and stops before the next one.
                for t in range(k):
                    total += grid[top + t][c + t] + grid[r + t][right - t]
                    total += grid[bottom - t][c - t] + grid[r - t][left + t]
                sums.add(total)
                k += 1
    return sorted(sums, reverse=True)[:3]
