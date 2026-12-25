def is_winner(player1: list[int], player2: list[int]) -> int:
    # Wrong on purpose: only the turn just before is checked, so a strike two turns back is missed.
    def score(pins: list[int]) -> int:
        total = 0
        for i, x in enumerate(pins):
            strike_recent = i >= 1 and pins[i - 1] == 10
            turn_score = 2 * x if strike_recent else x
            total += turn_score
        return total

    a = score(player1)
    b = score(player2)
    if a > b:
        return 1
    if b > a:
        return 2
    return 0
