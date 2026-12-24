def min_knight_moves(x: int, y: int) -> int:
    # Wrong on purpose: one square of room cuts off the short routes to a target right beside the origin.
    margin = 1
    lo_x, hi_x = min(0, x) - margin, max(0, x) + margin
    lo_y, hi_y = min(0, y) - margin, max(0, y) + margin
    rows, cols = hi_y - lo_y + 1, hi_x - lo_x + 1
    jumps = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    target = (hi_y - y, x - lo_x)
    newest = {(hi_y, -lo_x)}  # the origin, as a row and a column of the box
    seen = set(newest)
    moves = 0
    while newest and target not in newest:
        moves += 1
        reached = {(row - dy, col + dx) for row, col in newest for dx, dy in jumps}
        newest = {(row, col) for row, col in reached - seen if 0 <= row < rows and 0 <= col < cols}
        seen |= newest
    return moves if newest else -1
