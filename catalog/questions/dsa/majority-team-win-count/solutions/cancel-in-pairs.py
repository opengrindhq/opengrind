def winning_team(outcomes: list[str]) -> str:
    games = len(outcomes)
    cancelled = [False] * games
    for i in range(games):
        outcome = outcomes[i]
        partner = 0
        if outcome == 'A':
            # Find the first win of Team B that is not cancelled yet.
            while partner < games and (outcomes[partner] == 'A' or cancelled[partner]):
                partner += 1
            if partner == games:
                return 'A'
            cancelled[partner] = True
    return 'B'
