def coin_game_winner(n: int, a: int, b: int) -> int:
    def wins(pile):
        # Does the player to move win from this many coins?
        for move in (1, a, b):
            left = pile - move
            if left >= 0:
                theirs = wins(left)  # does the other player win from what is left?
                good = not theirs
                if good:
                    return True
        return False

    return 1 if wins(n) else 0
