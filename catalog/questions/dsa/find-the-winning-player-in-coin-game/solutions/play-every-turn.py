def winning_player(x: int, y: int) -> str:
    player, other = "Alice", "Bob"
    while True:
        can_move = x >= 1 and y >= 4  # a turn is always one coin worth 75 and four worth 10
        if not can_move:
            return other  # the player to move is stuck, so the other one wins
        x -= 1
        y -= 4
        player, other = other, player
