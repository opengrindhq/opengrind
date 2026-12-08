def valid_tic_tac_toe(board):
    # Wrong on purpose: only the mark counts are checked.
    flat = "".join(board)
    x_count = flat.count("X")
    o_count = flat.count("O")
    return x_count == o_count or x_count == o_count + 1
