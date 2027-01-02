def best_guess(n: int, rival: int) -> int:
    best = 1
    best_wins = 0
    for guess in range(1, n + 1):
        wins = 0
        for draw in range(1, n + 1):
            if abs(draw - guess) < abs(draw - rival):  # a tie goes to the rival
                wins += 1
        # Strictly more, so the smallest of equal guesses stays.
        if wins > best_wins:
            best = guess
            best_wins = wins
    return best
