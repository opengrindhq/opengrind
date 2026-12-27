LINES = [(0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6)]


def winner(cells):
    for a, b, c in LINES:
        if cells[a] != '_' and cells[a] == cells[b] == cells[c]:
            return cells[a]
    return None


def value(cells, turn):
    # The score X ends with from this board, when both players play perfectly.
    won = winner(cells)
    left = cells.count('_')
    if won == 'X':
        result = 1
    elif won == 'O':
        result = -1
    elif left == 0:
        result = 0
    else:
        replies = []
        for i in range(9):
            if cells[i] == '_':
                cells[i] = turn
                replies.append(value(cells, 'O' if turn == 'X' else 'X'))
                cells[i] = '_'
        result = max(replies) if turn == 'X' else min(replies)
    return result


def best_move(board: list[str]) -> list[int]:
    cells = list(''.join(board))
    empty = [spot for spot in range(9) if cells[spot] == '_']
    best_score = None
    for spot in empty:
        row, col = spot // 3, spot % 3
        cells[spot] = 'X'
        score = value(cells, 'O')
        cells[spot] = '_'
        # Only a higher score replaces the best, so a tie keeps the earlier square.
        if best_score is None or score > best_score:
            best_score, best_row, best_col = score, row, col
    answer = [best_score, best_row, best_col]
    return answer
