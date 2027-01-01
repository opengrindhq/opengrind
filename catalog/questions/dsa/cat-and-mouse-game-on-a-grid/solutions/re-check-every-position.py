MOUSE_TURN, CAT_TURN = 0, 1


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

    # won[turn][mouse][cat] is 1 once the mouse is known to win from there. At first, only when it is on the food.
    won = [[[1 if mouse == food and cat != food else 0 for cat in range(cells)] for mouse in range(cells)] for turn in range(2)]

    while True:
        # Go over every position that is not won yet, using only what earlier sweeps found.
        found = []
        for mouse in open_cells:
            for cat in open_cells:
                if mouse == cat or mouse == food or cat == food:
                    continue
                if not won[MOUSE_TURN][mouse][cat]:
                    # The mouse moves: one move into a won position is enough.
                    moves = mouse_moves[mouse]
                    good_moves = 0
                    for spot in moves:
                        good_moves += won[CAT_TURN][spot][cat]
                    if good_moves > 0:
                        found.append((MOUSE_TURN, mouse, cat))
                if not won[CAT_TURN][mouse][cat]:
                    # The cat moves: the mouse wins only if every cat move ends in a won position.
                    moves = cat_moves[cat]
                    good_moves = 0
                    for spot in moves:
                        good_moves += won[MOUSE_TURN][mouse][spot]
                    if good_moves == len(moves):
                        found.append((CAT_TURN, mouse, cat))
        if not found:
            break
        for turn, mouse, cat in found:
            won[turn][mouse][cat] = 1

    return won[MOUSE_TURN][mouse_start][cat_start] == 1
