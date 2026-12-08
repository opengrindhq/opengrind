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
    out = []
    for _ in range(4):
        cells = [(c, -r) for r, c in cells]
        min_r = min(r for r, _ in cells)
        min_c = min(c for _, c in cells)
        cells = [(r - min_r, c - min_c) for r, c in cells]
        out.append(cells)
    return out


def max_lines_cleared(board: list[list[int]], piece: str) -> int:
    width = 12
    height = len(board)
    top = [0] * width
    for c in range(width):
        for r in range(height):
            if board[r][c]:
                top[c] = r + 1
    filled = [sum(row) for row in board]
    best = 0
    for cells in rotations(BASE[piece]):
        span = max(c for _, c in cells)
        for x in range(width - span):
            base = max(top[x + c] - r for r, c in cells)
            added = {}
            for r, _ in cells:
                added[base + r] = added.get(base + r, 0) + 1
            lines = 0
            for row, k in added.items():
                have = filled[row] if row < height else 0
                if have + k == width:
                    lines += 1
            best = max(best, lines)
    return best
