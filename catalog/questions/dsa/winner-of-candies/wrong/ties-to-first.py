def winner_of_candies(x: int, y: int) -> bool:
    # Wrong on purpose: a tie is read as a win for the first player.
    return x >= y
