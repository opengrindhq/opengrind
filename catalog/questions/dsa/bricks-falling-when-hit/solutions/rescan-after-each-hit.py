from collections import deque


def hit_bricks(grid: list[list[int]], hits: list[list[int]]) -> list[int]:
    rows, cols = len(grid), len(grid[0])
    board = [row[:] for row in grid]
    result = []
    for r, c in hits:
        if board[r][c] == 0:
            result.append(0)
            continue
        board[r][c] = 0
        held = [[False] * cols for _ in range(rows)]
        queue = deque()
        for j in range(cols):
            if board[0][j] == 1:
                held[0][j] = True
                queue.append((0, j))
        while queue:
            x, y = queue.popleft()
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if 0 <= nx < rows and 0 <= ny < cols and board[nx][ny] == 1 and not held[nx][ny]:
                    held[nx][ny] = True
                    queue.append((nx, ny))
        fallen = 0
        for x in range(rows):
            for y in range(cols):
                if board[x][y] == 1 and not held[x][y]:
                    board[x][y] = 0
                    fallen += 1
        result.append(fallen)
    return result
