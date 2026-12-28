def winner_of_candies(x: int, y: int) -> bool:
    holds = [x, y]
    player = 0
    move = 1
    while holds[player] >= move:
        left = holds[player] - move
        holds[player] = left
        holds[1 - player] += move
        player = 1 - player
        move += 1
    # The player who could not give the required amount loses.
    return player == 1
