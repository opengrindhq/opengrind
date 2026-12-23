ALL = 0b1111111110  # bits 1 to 9: the digits still allowed


def solve_sudoku(board: list[list[str]]) -> None:
    todo = [(r, c) for r in range(9) for c in range(9) if board[r][c] == "."]
    # The digits used in each row, column and box. A digit appears once in each, so adding its bits up sets them.
    bits = [[0 if d == "." else 1 << int(d) for d in row] for row in board]
    rows = [sum(row) for row in bits]
    cols = [sum(col) for col in zip(*bits)]
    boxes = [sum(bits[3 * (b // 3) + i // 3][3 * (b % 3) + i % 3] for i in range(9)) for b in range(9)]

    def options(r, c):
        return ALL & ~(rows[r] | cols[c] | boxes[3 * (r // 3) + c // 3])

    def fill(left):
        if not left:
            return True
        # The blank with the fewest digits left is the most constrained one: try it first.
        counts = {cell: bin(options(*cell)).count("1") for cell in left}
        cell = min(counts, key=counts.get)
        fewest = counts[cell]
        r, c = cell
        left.remove(cell)
        mask = options(r, c)
        b = 3 * (r // 3) + c // 3
        for d in range(1, 10):
            bit = 1 << d
            if mask & bit:
                board[r][c] = str(d)
                rows[r] |= bit
                cols[c] |= bit
                boxes[b] |= bit
                if fill(left):
                    return True
                rows[r] ^= bit
                cols[c] ^= bit
                boxes[b] ^= bit
        board[r][c] = "."
        left.append(cell)
        return False

    fill(todo)
