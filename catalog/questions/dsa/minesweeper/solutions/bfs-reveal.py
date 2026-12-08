from collections import deque

OFFSETS = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]


def update_board(board, click):
    rows, cols = len(board), len(board[0])
    r0, c0 = click
    if board[r0][c0] == "M":
        board[r0][c0] = "X"
        return board
    todo = deque([(r0, c0)])
    while todo:
        r, c = todo.popleft()
        if board[r][c] != "E":  # already opened through another blank
            continue
        around = [(r + dr, c + dc) for dr, dc in OFFSETS if 0 <= r + dr < rows and 0 <= c + dc < cols]
        mines = sum(board[nr][nc] == "M" for nr, nc in around)
        if mines:
            board[r][c] = str(mines)
            continue
        board[r][c] = "B"
        todo.extend((nr, nc) for nr, nc in around if board[nr][nc] == "E")
    return board
