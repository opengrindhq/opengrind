def valid_tic_tac_toe(board):
    flat = "".join(board)
    x_count = flat.count("X")
    o_count = flat.count("O")
    # X moves first, so X has as many marks as O, or one more.
    if x_count != o_count and x_count != o_count + 1:
        return False
    lines = ((0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6))
    x_wins = o_wins = False
    for a, b, c in lines:
        who = flat[a]
        full = who != " " and who == flat[b] == flat[c]
        if full:
            if who == "X":
                x_wins = True
            else:
                o_wins = True
    if x_wins and o_wins:
        return False
    # A game ends on the winner's own move, so the winner's count is fixed by the turn order.
    if x_wins and x_count != o_count + 1:
        return False
    if o_wins and x_count != o_count:
        return False
    return True
