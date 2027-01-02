def minimum_moves(grid: list[list[int]]) -> int:
    n = len(grid)
    unreachable = 2 * n * n + 1  # more moves than there are positions
    best = unreachable
    empty = {(r, c) for r in range(n) for c in range(n) if grid[r][c] == 0}

    def follow(r: int, c: int, pose: str, move: str, count: int) -> None:
        """Follow every route on from here. `move` is how the snake got here, after `count` moves."""
        nonlocal best
        if r == n - 1 and c == n - 2:
            length = count  # only a flat snake fits here: this is the goal
            best = min(best, length)
            return
        if pose == "flat":
            tip = (r, c + 2) in empty  # the cell a slide right needs
            pair = (r + 1, c) in empty and (r + 1, c + 1) in empty  # the cells a slide down or a turn needs
        else:
            tip = (r + 2, c) in empty  # the cell a slide down needs
            pair = (r, c + 1) in empty and (r + 1, c + 1) in empty  # the cells a slide right or a turn needs
        if not tip and not pair:
            length = unreachable  # stuck
            return
        if pose == "flat":
            if tip:
                follow(r, c + 1, "flat", "right", count + 1)
            if pair:
                follow(r + 1, c, "flat", "down", count + 1)
        else:
            if pair:
                follow(r, c + 1, "up", "right", count + 1)
            if tip:
                follow(r + 1, c, "up", "down", count + 1)
        if pair and move != "turn":  # turning straight back wastes two moves
            follow(r, c, "up" if pose == "flat" else "flat", "turn", count + 1)

    follow(0, 0, "flat", "start", 0)
    return -1 if best == unreachable else best
