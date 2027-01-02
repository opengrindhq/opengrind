def tiling_rectangle(n: int, m: int) -> int:
    best = [n * m + 1]

    def search(board: list[list[int]], count: int) -> None:
        r, c = n - 1, 0
        while r >= 0 and board[r][c] != 0:
            c += 1
            if c == m:
                c = 0
                r -= 1
        if r < 0:
            best[0] = min(best[0], count)
            return
        run = 0
        while c + run < m and board[r][c + run] == 0:
            run += 1
        for side in range(min(run, r + 1), 0, -1):
            after = [row[:] for row in board]
            for i in range(r - side + 1, r + 1):
                for j in range(c, c + side):
                    after[i][j] = count + 1
            search(after, count + 1)

    # The last row is the lowest, and 0 is an empty cell.
    search([[0] * m for _ in range(n)], 0)
    return best[0]
