def sum_remoteness(grid: list[list[int]]) -> int:
    n = len(grid)
    total = 0
    for i in range(n):
        for j in range(n):
            if grid[i][j] != -1:
                total += grid[i][j]
    seen = [[False] * n for _ in range(n)]
    answer = 0
    for i in range(n):
        for j in range(n):
            if grid[i][j] == -1 or seen[i][j]:
                continue
            seen[i][j] = True
            stack = [(i, j)]
            size = 0
            part = 0
            while stack:
                x, y = stack.pop()
                size += 1
                part += grid[x][y]
                for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
                    if 0 <= nx < n and 0 <= ny < n and grid[nx][ny] != -1 and not seen[nx][ny]:
                        seen[nx][ny] = True
                        stack.append((nx, ny))
            outside = total - part  # what each cell of this group can't reach
            adds = size * outside
            answer += adds
    return answer
