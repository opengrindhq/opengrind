def climb_leaderboard(leaderboard: list[int], scores: list[int]) -> list[int]:
    distinct = []
    for s in leaderboard:
        if not distinct or distinct[-1] != s:
            distinct.append(s)
    # The game scores never fall, so a board score passed once stays passed.
    above = len(distinct)  # how many different board scores are not passed yet
    ranks = []
    for s in scores:
        while above > 0 and distinct[above - 1] <= s:
            above -= 1
        ranks.append(above + 1)
    return ranks
