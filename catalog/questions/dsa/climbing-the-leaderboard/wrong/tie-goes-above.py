def climb_leaderboard(leaderboard: list[int], scores: list[int]) -> list[int]:
    # Wrong on purpose: a board score equal to the game score counts as above it.
    ranks = []
    for s in scores:
        above = len({x for x in leaderboard if x >= s})
        ranks.append(1 + above)
    return ranks
