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

        # Search from every brick in the top row. What the search reaches is held.
        held = {(0, col) for col in range(cols) if board[0][col] == 1}
        queue = deque(held)
        while queue:
            x, y = queue.popleft()
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if 0 <= nx < rows and 0 <= ny < cols and board[nx][ny] == 1 and (nx, ny) not in held:
                    held.add((nx, ny))
                    queue.append((nx, ny))

        # Every other brick falls, and leaves the board.
        fallen = [(x, y) for x in range(rows) for y in range(cols) if board[x][y] == 1 and (x, y) not in held]
        for x, y in fallen:
            board[x][y] = 0
        result.append(len(fallen))
    return result
