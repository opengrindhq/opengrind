from collections import deque

OFFSETS = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]


def update_board(board, click):
    rows, cols = len(board), len(board[0])
    r0, c0 = click
    if board[r0][c0] == "M":
        board[r0][c0] = "X"
        return board
    queue = deque([(r0, c0)])
    while queue:
        r, c = queue.popleft()
        cell = board[r][c]
        if cell != "E":  # already opened through another blank
            continue
        around = [(r + dr, c + dc) for dr, dc in OFFSETS if 0 <= r + dr < rows and 0 <= c + dc < cols]
        mines = sum(board[nr][nc] == "M" for nr, nc in around)
        if mines > 0:
            board[r][c] = str(mines)  # a digit stops here
            continue
        board[r][c] = "B"
        joined = [(nr, nc) for nr, nc in around if board[nr][nc] == "E"]
        queue.extend(joined)
    return board
