def judge_circle(moves):
    # Wrong on purpose: only the up and down moves are checked.
    return moves.count("U") == moves.count("D")
