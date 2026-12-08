def diagonal_gap(grid: list[list[int]]) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    answer = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            up, down = set(), set()
            a, b = r - 1, c - 1
            while a >= 0 and b >= 0:
                up.add(grid[a][b])
                a -= 1
                b -= 1
            a, b = r + 1, c + 1
            while a < m and b < n:
                down.add(grid[a][b])
                a += 1
                b += 1
            answer[r][c] = abs(len(up) - len(down))
    return answer
