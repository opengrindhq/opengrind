def knight_tour(n: int, m: int) -> list[list[int]]:
    moves = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    board = [[0] * m for _ in range(n)]
    total = n * m

    def free(r, c):
        return 0 <= r < n and 0 <= c < m and board[r][c] == 0

    def open_moves(r, c):
        return sum(1 for dr, dc in moves if free(r + dr, c + dc))

    def extend(r, c, step):
        if step > total:
            return True
        options = []
        for dr, dc in moves:
            nr, nc = r + dr, c + dc
            if free(nr, nc):
                options.append((open_moves(nr, nc), nr, nc))
        options.sort()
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
