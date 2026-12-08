ALL = 0b1111111110  # bits 1 to 9: the digits still allowed


def solve_sudoku(board: list[list[str]]) -> None:
    rows, cols, boxes = [0] * 9, [0] * 9, [0] * 9
    todo = []
    for r in range(9):
        for c in range(9):
            if board[r][c] == ".":
                todo.append((r, c))
            else:
                bit = 1 << int(board[r][c])
                rows[r] |= bit
                cols[c] |= bit
                boxes[3 * (r // 3) + c // 3] |= bit

    def options(r, c):
        return ALL & ~(rows[r] | cols[c] | boxes[3 * (r // 3) + c // 3])

    def fill(left):
        if not left:
            return True
        # The blank with the fewest digits left is the most constrained one: try it first.
        best = min(range(len(left)), key=lambda i: bin(options(*left[i])).count("1"))
        r, c = left[best]
        rest = left[:best] + left[best + 1:]
        mask = options(r, c)
        b = 3 * (r // 3) + c // 3
        for d in range(1, 10):
            bit = 1 << d
            if mask & bit:
                board[r][c] = str(d)
                rows[r] |= bit
                cols[c] |= bit
                boxes[b] |= bit
                if fill(rest):
                    return True
                rows[r] ^= bit
                cols[c] ^= bit
                boxes[b] ^= bit
        board[r][c] = "."
        return False

    fill(todo)
