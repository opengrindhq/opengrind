def knight_tour(n: int, m: int) -> list[list[int]]:
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    board = [[0] * m for _ in range(n)]
    total = n * m

    def unused(r, c):
        # The squares one jump from (r, c) that hold no label yet.
        return [(r + dr, c + dc) for dr, dc in moves
                if 0 <= r + dr < n and 0 <= c + dc < m and board[r + dr][c + dc] == 0]

    def extend(r, c, step):
        if step > total:
            return True
        options = sorted((len(unused(nr, nc)), nr, nc) for nr, nc in unused(r, c))
        for _, nr, nc in options:
            board[nr][nc] = step
            if extend(nr, nc, step + 1):
                return True
            board[nr][nc] = 0
        return False

    board[0][0] = 1
    if extend(0, 0, 2):
        return board
    return [[-1] * m for _ in range(n)]
