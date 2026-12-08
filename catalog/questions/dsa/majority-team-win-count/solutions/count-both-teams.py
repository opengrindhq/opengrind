def winning_team(outcomes: list[str]) -> str:
    wins_a = 0
    wins_b = 0
    for outcome in outcomes:
        if outcome == 'A':
            wins_a += 1
        else:
            wins_b += 1
    return 'A' if wins_a > wins_b else 'B'
