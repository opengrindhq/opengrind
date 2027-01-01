UNDECIDED, MOUSE_WINS, CAT_WINS = 0, 1, 2


def can_mouse_win(grid: list[str], cat_jump: int, mouse_jump: int) -> bool:
    rows, cols = len(grid), len(grid[0])
    # The cell at row r, column c gets the number r * cols + c.
    text = "".join(grid)
    cells = len(text)
    food, mouse_start, cat_start = text.find("F"), text.find("M"), text.find("C")

    def reach(start, jump):
        # The cells where an animal on `start` can end its turn: the same cell, or 1 to `jump` cells along one line.
        row, col = divmod(start, cols)
        spots = [start]
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            for r, c in ((row + dr * step, col + dc * step) for step in range(1, jump + 1)):
                if not (0 <= r < rows and 0 <= c < cols) or grid[r][c] == "#":
                    break
                spots.append(r * cols + c)
        return spots

    open_cells = [cell for cell in range(cells) if text[cell] != "#"]
    mouse_moves = {cell: reach(cell, mouse_jump) for cell in open_cells}
    cat_moves = {cell: reach(cell, cat_jump) for cell in open_cells}

    # A position is turn, mouse, cat. Turn 0: the mouse moves next; turn 1: the cat moves next.
    # It is over at once if the cat is on the mouse or the food, or the mouse is on the food.
    result = [
        [[CAT_WINS if cat in (mouse, food) else MOUSE_WINS if mouse == food else UNDECIDED for cat in range(cells)] for mouse in range(cells)]
        for turn in range(2)
    ]
    moves_left = [
        [[len(mouse_moves.get(mouse, ()))] * cells for mouse in range(cells)],
        [[len(cat_moves.get(cat, ())) for cat in range(cells)] for mouse in range(cells)],
    ]
    queue = [(mouse, cat, turn) for mouse in open_cells for cat in open_cells for turn in range(2) if result[turn][mouse][cat]]

    # `queue` grows while this loop walks it: first settled, first looked at.
    for mouse, cat, turn in queue:
        winner = result[turn][mouse][cat]
        if turn == 1:
            # The mouse has just moved here from `before`, so settle the position it moved from.
            for before in mouse_moves[mouse]:
                if result[0][before][cat] == UNDECIDED:
                    moves_left[0][before][cat] -= 1
                    if winner == MOUSE_WINS or moves_left[0][before][cat] == 0:
                        result[0][before][cat] = winner
                        queue.append((before, cat, 0))
        else:
            # The cat has just moved here from `before`, so settle the position it moved from.
            for before in cat_moves[cat]:
                if result[1][mouse][before] == UNDECIDED:
                    moves_left[1][mouse][before] -= 1
                    if winner == CAT_WINS or moves_left[1][mouse][before] == 0:
                        result[1][mouse][before] = winner
                        queue.append((mouse, before, 1))

    # A position still undecided is one where the mouse can't force its way to the food, so the cat wins it.
    return result[0][mouse_start][cat_start] == MOUSE_WINS
