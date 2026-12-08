def get_biggest_three(grid):
    m, n = len(grid), len(grid[0])
    sums = set()
    for r in range(m):
        for c in range(n):
            k = 0
            while r - k >= 0 and r + k < m and c - k >= 0 and c + k < n:
                if k == 0:
                    sums.add(grid[r][c])
                else:
                    total = 0
                    for t in range(k):
                        total += grid[r - k + t][c + t]
                        total += grid[r + t][c + k - t]
                        total += grid[r + k - t][c - t]
                        total += grid[r - t][c - k + t]
                    sums.add(total)
                k += 1
    return sorted(sums, reverse=True)[:3]
