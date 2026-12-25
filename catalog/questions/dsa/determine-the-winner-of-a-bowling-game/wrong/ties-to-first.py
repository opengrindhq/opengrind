def is_winner(player1: list[int], player2: list[int]) -> int:
    # Wrong on purpose: a tie is reported as a win for player 1.
    def score(pins: list[int]) -> int:
        total = 0
        for i, x in enumerate(pins):
            strike_recent = (i >= 1 and pins[i - 1] == 10) or (i >= 2 and pins[i - 2] == 10)
            turn_score = 2 * x if strike_recent else x
            total += turn_score
        return total

    a = score(player1)
    b = score(player2)
    return 2 if b > a else 1
