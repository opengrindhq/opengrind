# Each cell is (rows up, columns right) from the piece's bottom left corner.
BASE = {
    'I': [(0, 0), (0, 1), (0, 2), (0, 3)],
    'O': [(0, 0), (0, 1), (1, 0), (1, 1)],
    'T': [(0, 0), (0, 1), (0, 2), (1, 1)],
    'L': [(0, 0), (0, 1), (0, 2), (1, 2)],
    'J': [(0, 0), (0, 1), (0, 2), (1, 0)],
    'S': [(0, 0), (0, 1), (1, 1), (1, 2)],
    'Z': [(0, 1), (0, 2), (1, 0), (1, 1)],
}


def rotations(cells):
    turns = []
    for _ in range(4):
        turned = [(c, -r) for r, c in cells]
        min_r = min(r for r, _ in turned)
        min_c = min(c for _, c in turned)
        cells = [(r - min_r, c - min_c) for r, c in turned]
        turns.append(cells)
    return turns


def max_lines_cleared(board: list[list[int]], piece: str) -> int:
    width = 12
    height = len(board)
    top = [max([r + 1 for r in range(height) if board[r][c]], default=0) for c in range(width)]
    filled = [sum(row) for row in board] + [0] * 4  # four empty rows above the stack
    best = 0
    for cells in rotations(BASE[piece]):
        span = max(c for _, c in cells)
        adds = [[r for r, _ in cells].count(row) for row in range(4)]
        cleared = []
        for x in range(width - span):
            rests = [top[x + c] - r for r, c in cells]
            base = max(rests)
            cleared.append(sum([filled[base + row] + adds[row] == width for row in range(4)]))
        best = max(best, max(cleared))
    return best
