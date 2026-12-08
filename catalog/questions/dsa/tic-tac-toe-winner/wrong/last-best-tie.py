LINES = [(0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6)]


def winner(cells):
    for a, b, c in LINES:
        if cells[a] != '_' and cells[a] == cells[b] == cells[c]:
            return cells[a]
    return None


def value(cells, turn):
    w = winner(cells)
    if w == 'X':
        return 1
    if w == 'O':
        return -1
    empty = [i for i in range(9) if cells[i] == '_']
    if not empty:
        return 0
    results = []
    for i in empty:
        cells[i] = turn
        results.append(value(cells, 'O' if turn == 'X' else 'X'))
        cells[i] = '_'
    return max(results) if turn == 'X' else min(results)


def best_move(board: list[str]) -> list[int]:
    cells = list(''.join(board))
    best_score, best_pos = None, None
    for i in range(9):
        if cells[i] != '_':
            continue
        cells[i] = 'X'
        score = value(cells, 'O')
        cells[i] = '_'
        # Wrong on purpose: >= keeps the last of several equal moves, not the first.
        if best_score is None or score >= best_score:
            best_score, best_pos = score, i
    return [best_score, best_pos // 3, best_pos % 3]
