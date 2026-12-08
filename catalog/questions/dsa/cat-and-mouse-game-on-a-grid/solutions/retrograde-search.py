MOUSE_WINS, CAT_WINS = 1, 2


def can_mouse_win(grid: list[str], cat_jump: int, mouse_jump: int) -> bool:
    rows, cols = len(grid), len(grid[0])
    cells = rows * cols
    mouse = cat = food = -1
    open_cells = []
    for r in range(rows):
        for c in range(cols):
            ch = grid[r][c]
            if ch == "#":
                continue
            p = r * cols + c
            open_cells.append(p)
            if ch == "M":
                mouse = p
            elif ch == "C":
                cat = p
            elif ch == "F":
                food = p

    def reach(p, jump):
        # Where an animal can end a turn: staying put, or 1 to jump cells in a straight line.
        r, c = divmod(p, cols)
        spots = [p]
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            for step in range(1, jump + 1):
                nr, nc = r + dr * step, c + dc * step
                if not (0 <= nr < rows and 0 <= nc < cols) or grid[nr][nc] == "#":
                    break
                spots.append(nr * cols + nc)
        return spots

    mouse_moves = {p: reach(p, mouse_jump) for p in open_cells}
    cat_moves = {p: reach(p, cat_jump) for p in open_cells}

    # A state is (mouse cell, cat cell, turn). Turn 0 is the mouse's move, turn 1 is the cat's.
    result = [0] * (cells * cells * 2)
    degree = [0] * (cells * cells * 2)
    queue = []
    for m in open_cells:
        for c in open_cells:
            for turn in (0, 1):
                s = (m * cells + c) * 2 + turn
                if c == m or c == food:
                    result[s] = CAT_WINS
                elif m == food:
                    result[s] = MOUSE_WINS
                else:
                    degree[s] = len(mouse_moves[m]) if turn == 0 else len(cat_moves[c])
                    continue
                queue.append(s)

    for s in queue:
        winner = result[s]
        turn = s & 1
        m, c = divmod(s >> 1, cells)
        if turn == 1:
            # The mouse may have stepped here from m0, so m0 is the state to settle.
            for m0 in mouse_moves[m]:
                p = (m0 * cells + c) * 2
                if result[p]:
                    continue
                if winner == MOUSE_WINS:
                    result[p] = MOUSE_WINS
                    queue.append(p)
                else:
                    degree[p] -= 1
                    if degree[p] == 0:
                        result[p] = CAT_WINS
                        queue.append(p)
        else:
            # The cat may have stepped here from c0, so c0 is the state to settle.
            for c0 in cat_moves[c]:
                p = (m * cells + c0) * 2 + 1
                if result[p]:
                    continue
                if winner == CAT_WINS:
                    result[p] = CAT_WINS
                    queue.append(p)
                else:
                    degree[p] -= 1
                    if degree[p] == 0:
                        result[p] = MOUSE_WINS
                        queue.append(p)

    # Whatever is still unsettled never ends in the mouse's favour, so the cat wins it.
    return result[(mouse * cells + cat) * 2] == MOUSE_WINS
