from collections import deque


def hit_bricks(grid: list[list[int]], hits: list[list[int]]) -> list[int]:
    # Wrong on purpose: bricks that fall stay on the board, so a later hit counts them again.
    rows, cols = len(grid), len(grid[0])
    board = [row[:] for row in grid]
    result = []
    for r, c in hits:
        board[r][c] = 0
        held = set()
        queue = deque()
        for j in range(cols):
            if board[0][j] == 1:
                held.add((0, j))
                queue.append((0, j))
        while queue:
            x, y = queue.popleft()
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if 0 <= nx < rows and 0 <= ny < cols and board[nx][ny] == 1 and (nx, ny) not in held:
                    held.add((nx, ny))
                    queue.append((nx, ny))
        fallen = [(x, y) for x in range(rows) for y in range(cols) if board[x][y] == 1 and (x, y) not in held]
        result.append(len(fallen))
    return result
