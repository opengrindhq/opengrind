def winner_square_game(n):
    # Wrong on purpose: treats every move as removing one stone, so the first player wins exactly on odd piles.
    return n % 2 == 1
