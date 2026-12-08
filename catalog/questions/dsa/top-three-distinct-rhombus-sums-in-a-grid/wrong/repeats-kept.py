def get_biggest_three(grid):
    # Wrong on purpose: repeated sums are kept, so one value can take more than one place in the answer.
    m, n = len(grid), len(grid[0])
    sums = []
    for r in range(m):
        for c in range(n):
            sums.append(grid[r][c])
            k = 1
            while r - k >= 0 and r + k < m and c - k >= 0 and c + k < n:
                total = 0
                for t in range(k):
                    total += grid[r - k + t][c + t]
                    total += grid[r + t][c + k - t]
                    total += grid[r + k - t][c - t]
                    total += grid[r - t][c - k + t]
                sums.append(total)
                k += 1
    return sorted(sums, reverse=True)[:3]
