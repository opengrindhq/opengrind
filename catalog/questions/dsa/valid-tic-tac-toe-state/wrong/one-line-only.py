def valid_tic_tac_toe(board):
    # Wrong on purpose: a player with more than one line is treated as impossible.
    flat = "".join(board)
    lines = ((0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6))
    x_lines = sum(all(flat[i] == "X" for i in line) for line in lines)
    o_lines = sum(all(flat[i] == "O" for i in line) for line in lines)
    if x_lines > 1 or o_lines > 1:
        return False
    x_count = flat.count("X")
    o_count = flat.count("O")
    if x_count != o_count and x_count != o_count + 1:
        return False
    x_wins, o_wins = x_lines == 1, o_lines == 1
    if x_wins and o_wins:
        return False
    if x_wins and x_count != o_count + 1:
        return False
    if o_wins and x_count != o_count:
        return False
    return True
