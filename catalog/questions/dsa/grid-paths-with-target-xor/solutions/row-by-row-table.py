MOD = 10**9 + 7
VALUES = 16  # every number is below 16, so every XOR is too


def count_paths_with_xor_value(grid, k):
    n = len(grid[0])
    above = None  # the finished counts for the row above
    for r, row in enumerate(grid):
        current = []
        for j in range(n):
            g = row[j]
            ways = [0] * VALUES  # ways[x]: paths to this cell whose XOR, including this cell, is x
            if r == 0 and j == 0:
                ways[g] = 1
            else:
                for x in range(VALUES):
                    if r > 0:
                        ways[x ^ g] = (ways[x ^ g] + above[j][x]) % MOD
                    if j > 0:
                        ways[x ^ g] = (ways[x ^ g] + current[j - 1][x]) % MOD
            current.append(ways)
        above = current
    return above[n - 1][k]
