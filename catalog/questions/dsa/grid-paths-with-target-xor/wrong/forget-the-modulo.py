def count_paths_with_xor_value(grid, k):
    m, n = len(grid), len(grid[0])
    above = None  # the finished counts for the row above
    for r in range(m):
        current = []
        for j in range(n):
            g = grid[r][j]
            ways = [0] * 16
            if r == 0 and j == 0:
                ways[g] = 1
            else:
                for x in range(16):
                    if r > 0:
                        ways[x ^ g] += above[j][x]
                    if j > 0:
                        ways[x ^ g] += current[j - 1][x]
            current.append(ways)
        above = current
    return above[n - 1][k]
