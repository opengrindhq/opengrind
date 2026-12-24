def min_knight_moves(x: int, y: int) -> int:
    jumps = [(1, 2), (2, 1), (2, -1), (1, -2), (-1, -2), (-2, -1), (-2, 1), (-1, 2)]
    # A square and its mirror images take the same number of moves, so abs folds the board onto one quarter.
    target = (abs(y), abs(x))
    newest = {(0, 0)}  # the squares first reached in this round, each a row and a column
    seen = {(0, 0)}
    moves = 0
    while target not in newest:
        moves += 1
        reached = {(abs(row + dy), abs(col + dx)) for row, col in newest for dx, dy in jumps}
        newest = reached - seen
        seen |= newest
    return moves
